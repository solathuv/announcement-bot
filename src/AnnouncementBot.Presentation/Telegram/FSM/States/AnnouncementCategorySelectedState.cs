using Telegram.Bot;
using Telegram.Bot.Types;

namespace AnnouncementBot.Presentation.Telegram.FSM.States;

public class AnnouncementCategorySelectedState : IConversationState
{
    // Категория сохраняется в состоянии, чтобы после выбора кнопкой дождаться выбора шаблона
    // и не потерять контекст, если пользователь вместо нажатия напишет текст
    public Guid CategoryId { get; }

    public AnnouncementCategorySelectedState(Guid categoryId)
    {
        CategoryId = categoryId;
    }

    public async Task HandleAsync(ITelegramBotClient bot, Message message, CancellationToken ct)
        => await bot.SendMessage(message.Chat.Id, "⚠️ Выберите шаблон из списка выше.", cancellationToken: ct);
}