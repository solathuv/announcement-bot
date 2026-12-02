namespace AnnouncementBot.Application.DTOs;

// Флаг вычисляется в handler, чтобы UI не сравнивал подписки пользователя самостоятельно
public record CategorySubscriptionDto(
    Guid Id,
    string Name,
    bool IsSubscribed);