using Telegram.Bot;
using Telegram.Bot.Types;

namespace AnnouncementBot.Presentation.Telegram.FSM;

public interface IConversationState
{
    // Состояние само разбирает ввод и отправляет ответы: снаружи не нужно знать,
    // сколько шагов в диалоге и какие данные он накапливает
    Task HandleAsync(ITelegramBotClient bot, Message message, CancellationToken ct);
}