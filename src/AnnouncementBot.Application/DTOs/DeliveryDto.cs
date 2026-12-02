namespace AnnouncementBot.Application.DTOs;

// Код ошибки хранится числом, чтобы DTO не зависел от enum-а доставки
public record DeliveryDto(Guid Id, 
    Guid AnnouncementId, 
    long UserId, int ErrorCode, 
    DateTime? LastAttemptAt);