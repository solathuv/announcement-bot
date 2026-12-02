using AnnouncementBot.Presentation.Middlewares;
using AnnouncementBot.Presentation.Telegram.Callbacks.Interfaces;
using AnnouncementBot.Presentation.Telegram.Commands.Interfaces;
using AnnouncementBot.Presentation.Telegram.FSM;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;


namespace AnnouncementBot.Presentation.Telegram;

public class UpdateHandler : IUpdateHandler
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<UpdateHandler> _logger;
    private readonly ConversationStateStorage _stateStorage;
    private bool _isConnectionDown = false;

    public UpdateHandler(
        IServiceProvider serviceProvider,
        ILogger<UpdateHandler> logger,
        ConversationStateStorage stateStorage)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _stateStorage = stateStorage;
    }

    public async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken ct)
    {
        if (_isConnectionDown)
        {
            _logger.LogInformation("[СИСТЕМА] Соединение с Telegram API успешно восстановлено.");
            _isConnectionDown = false;
        }

        // Отдельный scope на каждый update: scoped-сервисы (DbContext, репозитории) нельзя переиспользовать
        // между параллельными событиями, а UpdateHandler живёт как singleton
        using var scope = _serviceProvider.CreateScope();
        var commands = scope.ServiceProvider.GetServices<IBotCommand>();
        var middlewares = scope.ServiceProvider.GetServices<IBotMiddleware>();

        await ExecuteMiddlewarePipelineAsync(update, middlewares,
            () => RouteAsync(botClient, update, commands, ct), ct);
    }

    private async Task ExecuteMiddlewarePipelineAsync(
        Update update,
        IEnumerable<IBotMiddleware> middlewares,
        Func<Task> final,
        CancellationToken ct)
    {
        // DI отдаёт middleware в порядке регистрации (первый — самый внешний), а Aggregate строит цепочку
        // с конца, поэтому Reverse: первый зарегистрированный получает управление первым и замыкает всю цепочку
        var pipeline = middlewares.Reverse().Aggregate(final,
            (next, middleware) => () => middleware.InvokeAsync(update, next, ct));

        await pipeline();
    }

    private async Task RouteAsync(
        ITelegramBotClient botClient,
        Update update,
        IEnumerable<IBotCommand> commands,
        CancellationToken ct)
    {
        if (update.Message?.Text is { } text)
        {
            await HandleMessageAsync(botClient, update.Message, commands, text.Trim(), ct);
        }
        else if (update.CallbackQuery is { } callbackQuery)
        {
            await HandleCallbackQueryAsync(botClient, callbackQuery, ct);
        }
        else
        {
            _logger.LogWarning("[ПРЕДУПРЕЖДЕНИЕ] Получен неизвестный тип события: {UpdateType}", update.Type);
        }
    }

    private async Task HandleMessageAsync(
        ITelegramBotClient botClient,
        Message message,
        IEnumerable<IBotCommand> commands,
        string text,
        CancellationToken ct)
    {
        var userId = message.From!.Id;
        _logger.LogInformation("[ВХОДЯЩЕЕ СООБЩЕНИЕ] ID: {UserId} | Текст: {Text}", userId, text);

        // /cancel обрабатывается до проверки FSM: иначе активное состояние перехватило бы команду
        // как обычный ввод и пользователь не смог бы выйти из сценария
        if (text == "/cancel" || text.StartsWith("/cancel "))
        {
            var activeState = _stateStorage.Get(userId);
            if (activeState is not null)
                _stateStorage.Clear(userId);

            var cancelCommand = commands.FirstOrDefault(c => c.Command == "/cancel");
            if (cancelCommand is not null)
            {
                await cancelCommand.ExecuteAsync(botClient, message, ct);
                return;
            }

            await botClient.SendMessage(
                message.Chat.Id,
                activeState is not null ? "[ОТМЕНА] Текущее действие успешно прервано." : "[ОТМЕНА] Активные действия в очереди отсутствуют.",
                cancellationToken: ct);
            return;
        }

        // Активное FSM-состояние важнее обычных команд: пока диалог не завершён,
        // любой текст (включая похожий на команду) трактуется как ответ пользователя
        var currentActiveState = _stateStorage.Get(userId);
        if (currentActiveState is not null)
        {
            await currentActiveState.HandleAsync(botClient, message, ct);
            return;
        }

        // Точное совпадение проверяется первым, затем — с аргументом после пробела,
        // чтобы команды с параметрами не путались с голыми
        var command = commands.FirstOrDefault(c => text == c.Command)
            ?? commands.FirstOrDefault(c => text.StartsWith(c.Command + " "));

        if (command is not null)
        {
            await command.ExecuteAsync(botClient, message, ct);
        }
        else
        {
            await botClient.SendMessage(
                message.Chat.Id,
                "[ОШИБКА] Неизвестная команда. Используйте /start для инициализации.",
                cancellationToken: ct);
        }
    }

    private async Task HandleCallbackQueryAsync(
        ITelegramBotClient botClient,
        CallbackQuery callbackQuery,
        CancellationToken ct)
    {
        var data = callbackQuery.Data ?? string.Empty;
        _logger.LogInformation("[ИНТЕРАКТИВ] ID: {UserId} | Нажата кнопка: {Data}", callbackQuery.From.Id, data);

        // Ответ отправляется до выбора handler: Telegram держит «часики» на кнопке,
        // пока callback не подтверждён, а на медленной обработке клиент успевает показать ошибку
        await botClient.AnswerCallbackQuery(callbackQuery.Id, cancellationToken: ct);

        // Scope создаётся отдельно для callback-ветки: медиатор и репозитории нужны уже после ответа Telegram
        using var scope = _serviceProvider.CreateScope();
        var callbackHandlers = scope.ServiceProvider.GetServices<ICallbackHandler>();
        var handler = callbackHandlers.FirstOrDefault(h => h.CanHandle(data));

        if (handler is not null)
            await handler.HandleAsync(botClient, callbackQuery, ct);
        else
            _logger.LogWarning("[ПРЕДУПРЕЖДЕНИЕ] Обработчик для callback-данных не найден: {Data}", data);
    }

    public Task HandlePollingErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken ct)
    {
        // Ошибка только логируется: библиотека сама повторит запрос, а проброс исключения
        // остановил бы цикл поллинга и бот перестал бы отвечать
        _logger.LogError("[ОШИБКА ПОЛЛИНГА] Long Polling сбой: {Message}", exception.Message);
        return Task.CompletedTask;
    }

    public Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, HandleErrorSource source, CancellationToken ct)
    {
        // Флаг нужен, чтобы при серии одинаковых сбоев не засорять лог,
        // а сообщение о восстановлении вывести ровно один раз
        if (!_isConnectionDown)
        {
            _isConnectionDown = true;
            _logger.LogError("[СБОЙ СОЕДИНЕНИЯ] Потеряна связь с Telegram API: {Message}", exception.Message);
        }

        return Task.CompletedTask;
    }
}