
using AnnouncementBot.Domain.Enums;

namespace AnnouncementBot.Domain.Entities
{
    public class AdminRequest
    {
        // Статус и поля проверки меняются только методами решения
        public Guid Id { get; private set; }
        public long RequesterId { get; private set; }
        // Цель необязательна: не все типы заявок указывают конкретного пользователя
        public long? TargetId { get; private set; } 
        public AdminRequestType Type { get; private set; }
        public string Details { get; private set; } = string.Empty;
        public AdminRequestStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? ReviewedAt { get; private set; }
        public long? ReviewedById { get; private set; }

        // Пустой конструктор нужен EF Core для материализации, создавать сущность через него нельзя
        private AdminRequest() { }

        public AdminRequest(long requesterId, long? targetId, 
            AdminRequestType type, string details)
        {
            RequesterId = requesterId;
            TargetId = targetId;
            Type = type;
            Details = details;
            // Новая заявка всегда начинается в ожидании решения
            Status = AdminRequestStatus.Pending;
            CreatedAt = DateTime.UtcNow;
        }

        // Решение фиксирует проверяющего и время, чтобы заявка не осталась без следов рассмотрения
        public void Approve(long reviewedById)
        {
            Status = AdminRequestStatus.Approved;
            ReviewedById = reviewedById;
            ReviewedAt = DateTime.UtcNow;
        }

        public void Reject(long reviewedById)
        {
            Status = AdminRequestStatus.Rejected;
            ReviewedById = reviewedById;
            ReviewedAt = DateTime.UtcNow;
        }

    }
}
