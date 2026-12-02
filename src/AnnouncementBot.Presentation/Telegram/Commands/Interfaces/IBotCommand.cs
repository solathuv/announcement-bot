using Telegram.Bot;
using Telegram.Bot.Types;

namespace AnnouncementBot.Presentation.Telegram.Commands.Interfaces
{
    // Общая абстракция нужна роутеру: он перебирает все зарегистрированные команды и не зависит от конкретных классов
    public interface IBotCommand
    {
        // Значение должно совпадать с текстом команды в Telegram, потому что маршрутизация идёт сравнением строк
        string Command { get; }
        // Message передаётся целиком, так как из него берутся ID отправителя и чат для ответа
        Task ExecuteAsync(ITelegramBotClient bot, Message message, CancellationToken ct);
    }
}
