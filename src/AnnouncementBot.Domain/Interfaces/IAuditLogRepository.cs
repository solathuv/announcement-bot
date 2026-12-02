using AnnouncementBot.Domain.Entities;

namespace AnnouncementBot.Domain.Interfaces
{
    public interface IAuditLogRepository
    {
        // Аудит только дописывается: изменение и удаление записей намеренно не предусмотрены
        Task AddAsync (AuditLog entity, CancellationToken ct = default);
    }
}
