using AnnouncementBot.Domain.Entities;
using AnnouncementBot.Domain.Enums;
using AnnouncementBot.Domain.Interfaces;
using AnnouncementBot.Infrastructure.Configuration;
using AnnouncementBot.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types.Enums;

namespace AnnouncementBot.Presentation.Telegram;

public class TelegramBotWorker : BackgroundService
{
    private readonly ITelegramBotClient _botClient;
    private readonly IUpdateHandler _updateHandler;
    private readonly ILogger<TelegramBotWorker> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly IHostApplicationLifetime _appLifetime;

    public TelegramBotWorker(
        ITelegramBotClient botClient,
        IUpdateHandler updateHandler,
        ILogger<TelegramBotWorker> logger,
        IServiceProvider serviceProvider,
        IHostApplicationLifetime appLifetime)
    {
        _botClient = botClient;
        _updateHandler = updateHandler;
        _logger = logger;
        _serviceProvider = serviceProvider;
        _appLifetime = appLifetime;
    }

    public override async Task StartAsync(CancellationToken cancellationToken)
    {
        // Готовность проверяется до base.StartAsync: ExecuteAsync не должен начать поллинг
        // раньше, чем поднимется база и появится связь с Telegram
        bool isDbReady = false;
        bool isTelegramReady = false;

        var delayInterval = TimeSpan.FromSeconds(10);

        _logger.LogInformation("[ИНИЦИАЛИЗАЦИЯ] Запуск проверки и подготовки необходимых ресурсов...");

        while (!cancellationToken.IsCancellationRequested)
        {
            if (!isDbReady)
            {
                _logger.LogInformation("[БАЗА ДАННЫХ] Проверка подключения к базе данных...");

                using var scope = _serviceProvider.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                try
                {
                    if (await dbContext.Database.CanConnectAsync(cancellationToken))
                    {
                        _logger.LogInformation("[БАЗА ДАННЫХ] Подключение к базе данных успешно установлено.");

                        // Супер-админ восстанавливается при каждом старте: конфиг — источник истины,
                        // иначе после потери данных бот останется без единственной роли с полными правами
                        await EnsureSuperAdminAsync(scope, cancellationToken);
                        isDbReady = true;
                    }
                    else
                    {
                        _logger.LogError("[БАЗА ДАННЫХ] Сбой подключения. База данных недоступна на указанном порту. Проверьте строку подключения или статус контейнера.");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning("[БАЗА ДАННЫХ] Исключение при проверке доступности: {Message}", ex.Message);
                }
            }

            if (isDbReady && !isTelegramReady)
            {
                _logger.LogInformation("[СИСТЕМА] Проверка соединения с Telegram API...");
                try
                {
                    var me = await _botClient.GetMe(cancellationToken);
                    _logger.LogInformation("[СИСТЕМА] Соединение с Telegram установлено. Имя бота: @{Username}", me.Username);
                    isTelegramReady = true;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning("[СИСТЕМА] Отсутствует связь с Telegram API: {Message}", ex.Message);
                }
            }

            if (isDbReady && isTelegramReady)
            {
                _logger.LogInformation("[ИНИЦИАЛИЗАЦИЯ] Все системные ресурсы успешно подготовлены. Бот готов к запуску.");
                break;
            }

            _logger.LogInformation("[ИНИЦИАЛИЗАЦИЯ] Ресурсы не готовы. Ожидание повторной проверки через 10 секунд...");

            try
            {
                await Task.Delay(delayInterval, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                // Отмена приходит при остановке хоста — просим приложение завершиться штатно,
                // не дожидаясь следующего круга ожидания
                _logger.LogWarning("[ИНИЦИАЛИЗАЦИЯ] Процесс проверки ресурсов был прерван отменой приложения.");
                _appLifetime.StopApplication();
                return;
            }
        }

        await base.StartAsync(cancellationToken);
    }

    private async Task EnsureSuperAdminAsync(IServiceScope scope, CancellationToken ct)
    {
        var superAdminConfig = scope.ServiceProvider
            .GetRequiredService<IOptions<SuperAdminConfiguration>>()
            .Value;

        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        var user = await unitOfWork.Users.GetByIdAsync(superAdminConfig.UserId, ct);

        if (user is null)
        {
            var superAdmin = new User(superAdminConfig.UserId, null);
            superAdmin.ChangeRole(UserRole.SuperAdmin);
            await unitOfWork.Users.AddAsync(superAdmin, ct);
            await unitOfWork.SaveChangesAsync(ct);
            _logger.LogInformation("[СУПЕР-АДМИН] Учетная запись SuperAdmin успешно создана. ID: {Id}", superAdminConfig.UserId);
        }
        else if (user.Role != UserRole.SuperAdmin)
        {
            user.ChangeRole(UserRole.SuperAdmin);
            await unitOfWork.Users.UpdateAsync(user, ct);
            await unitOfWork.SaveChangesAsync(ct);
            _logger.LogInformation("[СУПЕР-АДМИН] Роль SuperAdmin для пользователя успешно восстановлена. ID: {Id}", superAdminConfig.UserId);
        }
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Long polling выбран вместо webhook: не нужен публичный HTTPS-эндпоинт,
        // бот сам вытягивает обновления исходящими запросами
        var receiverOptions = new ReceiverOptions
        {
            // Обрабатываем только нужные типы апдейтов, остальные отбрасываются на стороне Telegram —
            // это экономит трафик и избавляет от лишних веток в UpdateHandler
            AllowedUpdates = new[] { UpdateType.Message, UpdateType.CallbackQuery },
            // Накопленные за время простоя апдейты сбрасываются, чтобы бот не отвечал на устаревшие команды
            DropPendingUpdates = true
        };

        _logger.LogInformation("[РАБОТА БОТА] Служба Long Polling успешно запущена. Ожидание обновлений...");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await _botClient.ReceiveAsync(
                    updateHandler: _updateHandler,
                    receiverOptions: receiverOptions,
                    cancellationToken: stoppingToken);
            }
            catch (OperationCanceledException)
            {
                // Штатная остановка хоста: выходим из цикла без логирования ошибки
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[ОШИБКА ПОЛЛИНГА] Критический сбой цикла Long Polling. Инициализация повторного подключения через 5 секунд...");
                // ReceiveAsync завершается при сетевом сбое, поэтому цикл перезапускает его,
                // выдерживая паузу, чтобы не долбить Telegram при недоступности сети
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }
}