using AnnouncementBot.Application.Common;
using AnnouncementBot.Domain.Entities;
using AnnouncementBot.Domain.Enums;
using AnnouncementBot.Domain.Interfaces;
using AnnouncementBot.Infrastructure.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types.Enums;

namespace AnnouncementBot.Infrastructure.BackgroundServices;

public class AnnouncementDeliveryWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ITelegramBotClient _botClient;
    private readonly ILogger<AnnouncementDeliveryWorker> _logger;
    private const int MaxRetryCount = 3;
    // Пачка ограничивает время удержания аренды и позволяет нескольким экземплярам делить очередь
    private const int ClaimBatchSize = 100;
    // Аренда должна переживать обработку пачки, но не задерживать восстановление после падения процесса
    private static readonly TimeSpan LockLease = TimeSpan.FromMinutes(30);
    private readonly TimeSpan Interval;
    // Флаг нужен, чтобы сообщение о восстановлении сети писалось один раз, а не на каждую успешную отправку
    private bool _wasNetworkDown = false;

    public AnnouncementDeliveryWorker(
        IServiceProvider serviceProvider,
        ITelegramBotClient botClient,
        ILogger<AnnouncementDeliveryWorker> logger,
        IOptions<BotConfiguration> botOptions)
    {
        _serviceProvider = serviceProvider;
        _botClient = botClient;
        _logger = logger;

        var minutes = int.TryParse(botOptions.Value.SenderInterval, out var interval) ? interval : 3;
        // Некорректный интервал в конфиге не должен ломать старт, поэтому берётся безопасное значение по умолчанию
        Interval = TimeSpan.FromMinutes(minutes);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("[СИСТЕМА] Воркер рассылки объявлений запущен.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessDeliveryQueueAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                // Штатная остановка приложения не должна выглядеть как критический сбой
                break;
            }
            catch (Exception ex)
            {
                // Ошибка одного цикла не должна убивать воркер: следующий запуск повторит обработку очереди
                _logger.LogError(ex, "[ОШИБКА] Критический сбой в цикле рассылки");
            }

            _logger.LogInformation("[СИСТЕМА] Ожидание следующего цикла | Интервал: {Minutes} мин [{Time}].", Interval.TotalMinutes, (DateTime.UtcNow + Interval));
            await Task.Delay(Interval, stoppingToken);
        }
    }

    private async Task ProcessDeliveryQueueAsync(CancellationToken ct)
    {
        _logger.LogInformation("[СИСТЕМА] Запуск обработки очереди рассылки | Время: {Time}", DateTime.UtcNow);

        // Время старта цикла отсекает записи, которые уже пытались отправить: иначе сетевые ошибки зациклят обработку
        var cycleStartedAt = DateTime.UtcNow;
        var processedAny = false;

        while (!ct.IsCancellationRequested)
        {
            using var scope = _serviceProvider.CreateScope();
            // Scope на пачку: после SaveChanges сущности остаются в трекере, новый scope не даёт ему расти
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            var pendingDeliveries = await unitOfWork.DeliveryStatuses.ClaimBatchAsync(
                MaxRetryCount, LockLease, ClaimBatchSize, cycleStartedAt, ct);

            if (pendingDeliveries.Count == 0)
            {
                if (!processedAny)
                    _logger.LogInformation("[СИСТЕМА] Нет доступных доставок | Очередь пуста или записи уже захвачены.");
                break;
            }

            processedAny = true;
            _logger.LogInformation("[СИСТЕМА] Захвачена пачка доставок | Количество: {Count}", pendingDeliveries.Count);

            await ProcessBatchAsync(unitOfWork, pendingDeliveries, ct);
        }

        if (processedAny)
            _logger.LogInformation("[СИСТЕМА] Обработка очереди завершена | Все доступные доставки обработаны.");
    }

    private async Task ProcessBatchAsync(
        IUnitOfWork unitOfWork,
        IReadOnlyList<DeliveryStatus> pendingDeliveries,
        CancellationToken ct)
    {
        var announcementIds = pendingDeliveries.Select(d => d.AnnouncementId).Distinct().ToList();
        // Объявления и категории грузятся один раз на пачку и кэшируются в словарях, чтобы не делать запрос на каждую доставку
        var allAnnouncements = await unitOfWork.Announcements.GetAllAsync(ct);
        var announcementsCache = allAnnouncements
            .Where(a => announcementIds.Contains(a.Id))
            .ToDictionary(a => a.Id);

        var categoryIds = announcementsCache.Values
            .Where(a => a.CategoryId.HasValue)
            .Select(a => a.CategoryId!.Value)
            .Distinct()
            .ToHashSet();
        var allCategories = await unitOfWork.Categories.GetAllAsync(ct);
        var categoriesCache = allCategories
            .Where(c => categoryIds.Contains(c.Id))
            .ToDictionary(c => c.Id);

        foreach (var delivery in pendingDeliveries)
        {
            if (!announcementsCache.TryGetValue(delivery.AnnouncementId, out var announcement))
            {
                // Объявление могли удалить после постановки в очередь: помечаем доставку, чтобы не пытаться снова
                _logger.LogWarning("[ПРЕДУПРЕЖДЕНИЕ] Объявление не найдено | ID: {Id} | Доставка отменена.", delivery.AnnouncementId);
                delivery.MarkAsFailed(DeliveryErrorStatus.NotFound);
                await SaveDeliveryAsync(unitOfWork, delivery);
                continue;
            }

            var categoryName = announcement.CategoryId.HasValue && categoriesCache.TryGetValue(announcement.CategoryId.Value, out var category)
                ? category.Name
                : "Без категории";

            try
            {
                await _botClient.SendMessage(
                    chatId: delivery.UserId,
                    text: $"📢 <b>{HtmlText.Escape(categoryName)}</b>\n\n{HtmlText.Escape(announcement.Text)}",
                    parseMode: ParseMode.Html,
                    cancellationToken: ct);

                if (_wasNetworkDown)
                {
                    _logger.LogInformation("[СИСТЕМА] Сетевое соединение восстановлено | Рассылка возобновлена.");
                    _wasNetworkDown = false;
                }

                delivery.MarkAsSent();
            }
            catch (ApiRequestException apiEx)
            {
                // Код Telegram приводится к доменному статусу, чтобы по БД можно было понять причину отказа без парсинга текста
                var errorStatus = apiEx.ErrorCode switch
                {
                    400 => DeliveryErrorStatus.BadRequest,
                    401 => DeliveryErrorStatus.Unauthorized,
                    403 => DeliveryErrorStatus.Forbidden,
                    404 => DeliveryErrorStatus.NotFound,
                    429 => DeliveryErrorStatus.TooManyRequests,
                    500 => DeliveryErrorStatus.InternalServerError,
                    _ => DeliveryErrorStatus.BadRequest
                };

                _logger.LogWarning(
                    "[ПРЕДУПРЕЖДЕНИЕ] API ошибка Telegram | Код: {Code} | Пользователь: {UserId} | Текст: {Message}",
                    apiEx.ErrorCode, delivery.UserId, apiEx.Message);

                delivery.MarkAsFailed(errorStatus);
            }
            catch (RequestException requestEx)
            {
                _logger.LogError("[СБОЙ СОЕДИНЕНИЯ] Ошибка сети при отправке | Пользователь: {UserId} | Текст: {Message}",
                    delivery.UserId, requestEx.Message);

                // Сетевой сбой не вина получателя, поэтому попытку повторят в следующем цикле без сжигания лимита
                _wasNetworkDown = true;
                delivery.MarkAsFailed(DeliveryErrorStatus.NetworkError);
            }
            catch (TaskCanceledException) when (!ct.IsCancellationRequested)
            {
                _logger.LogError("[СБОЙ СОЕДИНЕНИЯ] Таймаут операции SendMessage | Пользователь: {UserId}", delivery.UserId);

                _wasNetworkDown = true;
                delivery.MarkAsFailed(DeliveryErrorStatus.NetworkError);
            }

            // Статус фиксируется сразу после каждой доставки: при падении процесса не придётся повторять уже отправленные
            // Полностью исключить дубль нельзя, но окно между отправкой и записью сокращается до одной транзакции
            await SaveDeliveryAsync(unitOfWork, delivery);

            // Пауза между отправками снижает риск упереться в лимиты Telegram при большой аудитории
            await Task.Delay(50, ct);
        }
    }

    private async Task SaveDeliveryAsync(IUnitOfWork unitOfWork, DeliveryStatus delivery)
    {
        try
        {
            // Неотменяемый токен нужен, чтобы штатная остановка приложения не потеряла уже отправленное сообщение
            await unitOfWork.SaveChangesAsync(CancellationToken.None);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[ОШИБКА] Не удалось сохранить статус доставки | ID: {Id}", delivery.Id);
            // Без сохранения нельзя продолжать: следующие отправки увеличат число возможных дублей
            throw;
        }
    }
}
