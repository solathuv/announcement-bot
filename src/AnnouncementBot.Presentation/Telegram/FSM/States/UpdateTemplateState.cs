using AnnouncementBot.Application.Commands.Templates;
using AnnouncementBot.Application.Common;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace AnnouncementBot.Presentation.Telegram.FSM.States;

public class UpdateTemplateState : IConversationState
{
    // Два шага разделяют имя и текст, чтобы можно было изменить только одно поле
    private enum Step { WaitingName, WaitingText }

    private readonly Guid _templateId;
    private readonly long _userId;
    private readonly ConversationStateStorage _stateStorage;
    private readonly IServiceScopeFactory _scopeFactory;
    private Step _step = Step.WaitingName;
    private string? _newName;

    public UpdateTemplateState(
        Guid templateId,
        long userId,
        ConversationStateStorage stateStorage,
        IServiceScopeFactory scopeFactory)
    {
        _templateId = templateId;
        _userId = userId;
        _stateStorage = stateStorage;
        _scopeFactory = scopeFactory;
    }

    public async Task HandleAsync(ITelegramBotClient bot, Message message, CancellationToken ct)
    {
        var input = message.Text?.Trim();

        if (string.IsNullOrWhiteSpace(input))
        {
            await bot.SendMessage(message.Chat.Id, "⚠️ Введите корректное текстовое значение.", cancellationToken: ct);
            return;
        }
        // /skip означает «оставить поле без изменений»: null не дойдёт до команды как новое значение
        if(input == "/skip")
        {
            input = null;
        }

        if (_step == Step.WaitingName)
        {
            // Имя запоминаем до следующего сообщения — команда выполнится только после ввода текста
            _newName = input;
            _step = Step.WaitingText;

            await bot.SendMessage(
                message.Chat.Id,
                $"📝 Новое название: <b>{HtmlText.Escape(_newName)}</b>\n\nТеперь введите новый текст шаблона:\nДля пропуска изменения введите /skip\n\nДля отмены введите /cancel",
                parseMode: ParseMode.Html,
                cancellationToken: ct);

            return;
        }

        // Scope на одно сообщение: состояние диалога живёт дольше scoped-зависимостей
        using var scope = _scopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        // Диалог завершается в любом исходе, поэтому состояние очищается и при ошибке
        try
        {
            await mediator.Send(new UpdateTemplateCommand(_templateId, _newName, input, _userId), ct);
            _stateStorage.Clear(_userId);

            await bot.SendMessage(
                message.Chat.Id,
                "✅ Шаблон обновлён.",
                cancellationToken: ct);
        }
        catch (Exception ex)
        {
            _stateStorage.Clear(_userId);
            await bot.SendMessage(message.Chat.Id, $"❌ {ex.Message}", cancellationToken: ct);
        }
    }
}