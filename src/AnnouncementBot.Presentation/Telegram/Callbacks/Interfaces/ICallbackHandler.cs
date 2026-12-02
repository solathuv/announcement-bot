using Telegram.Bot;
using Telegram.Bot.Types;

namespace AnnouncementBot.Presentation.Telegram.Callbacks.Interfaces;

// Абстракция позволяет роутеру перебирать обработчики через DI и не знать о конкретных классах
public interface ICallbackHandler
{
    // Роутер берёт первый обработчик, вернувший true, поэтому префиксы callback-данных не должны пересекаться
    bool CanHandle(string callbackData);
    // CallbackQuery содержит сообщение с кнопкой — это позволяет отредактировать его, а не отправлять новое
    Task HandleAsync(ITelegramBotClient bot, CallbackQuery callbackQuery, CancellationToken ct);
}