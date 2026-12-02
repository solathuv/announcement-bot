
namespace AnnouncementBot.Domain.Entities
{
    public class AuditLog
    {
        // Запись аудита неизменяема: править и удалять её через доменную модель нельзя
        public Guid Id { get; private set; }
        public long UserId { get; private set; }
        public string Action { get; private set; } = string.Empty;
        public string EntityName { get; private set; } = string.Empty;
        // Id бывают long и Guid, поэтому храним строкой
        public string EntityId { get; private set; } = string.Empty;
        public string? Details { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // Пустой конструктор нужен EF Core для материализации, создавать сущность через него нельзя
        private AuditLog() { }

        public AuditLog(long userId, string action,
            string entityName, string entityId, string? details)
        {
            UserId = userId;
            Action = action;
            EntityName = entityName;
            EntityId = entityId;
            Details = details;
            CreatedAt = DateTime.UtcNow;
        }
    }
}
