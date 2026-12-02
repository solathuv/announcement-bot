
using AnnouncementBot.Domain.Entities;
using AnnouncementBot.Domain.Interfaces;

namespace AnnouncementBot.Infrastructure.Persistence.Repositories
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly AppDbContext _context;
        // Репозиторий только регистрирует запись в контексте: сохранение остаётся за UnitOfWork
        public AuditLogRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(AuditLog entity, CancellationToken ct = default)
            // Журнал только дописывается: отсутствие Update/Delete здесь намеренное, история не должна переписываться
            => await _context.AuditLogs.AddAsync(entity, ct);
    }
}
