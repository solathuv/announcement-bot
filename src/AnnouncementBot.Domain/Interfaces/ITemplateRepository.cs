
using AnnouncementBot.Domain.Entities;

namespace AnnouncementBot.Domain.Interfaces
{
    public interface ITemplateRepository : IRepository<Template, Guid>
    {
        // Шаблоны фильтруются по автору, чтобы админ видел только свои
        Task<IReadOnlyList<Template>> GetByAdminIdAsync(long adminId, CancellationToken ct = default);
    }
}
