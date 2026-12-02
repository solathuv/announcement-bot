
using Telegram.Bot.Types;

namespace AnnouncementBot.Presentation.Middlewares
{
    // Общий контракт цепочки: каждый middleware сам решает, вызвать next() или прервать обработку
    public interface IBotMiddleware
    {
        Task InvokeAsync(Update update, Func<Task> next, CancellationToken ct);
    }
}
