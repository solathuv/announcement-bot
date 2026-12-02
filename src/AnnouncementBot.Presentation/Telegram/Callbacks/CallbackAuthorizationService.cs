using AnnouncementBot.Domain.Enums;
using AnnouncementBot.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace AnnouncementBot.Presentation.Telegram.Callbacks;

// Проверяет права пользователя перед выполнением callback-действия
// Вынесено в отдельный сервис, чтобы все обработчики одинаково проверяли права и не дублировали загрузку пользователя
public class CallbackAuthorizationService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public CallbackAuthorizationService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    // Проверяет, что роль пользователя не ниже требуемой
    // При недостатке прав уведомляет пользователя и возвращает false
    public async Task<bool> HasRoleAsync(
        ITelegramBotClient bot,
        CallbackQuery callbackQuery,
        UserRole requiredRole,
        CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        var user = await unitOfWork.Users.GetByIdAsync(callbackQuery.From.Id, ct);

        // UserRole упорядочен по возрастанию прав: User < Admin < SuperAdmin
        if (user is not null && user.Role >= requiredRole)
            return true;

        if (callbackQuery.Message is { } message)
        {
            await bot.SendMessage(
                message.Chat.Id,
                "⛔ У вас нет прав для этого действия.",
                cancellationToken: ct);
        }

        return false;
    }
}
