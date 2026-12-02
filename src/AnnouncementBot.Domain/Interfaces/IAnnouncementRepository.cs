using AnnouncementBot.Domain.Entities;

namespace AnnouncementBot.Domain.Interfaces
{
    public interface IAnnouncementRepository : IRepository<Announcement, Guid>
    {
        // Выборка по категории нужна для адресной рассылки
        Task<IReadOnlyList<Announcement>> GetByCategoryIdAsync(Guid categoryId, CancellationToken ct = default);
        // Админ видит только свои объявления
        Task<IReadOnlyList<Announcement>> GetByAdminIdAsync(long adminId, CancellationToken ct = default);
        // Полная выборка нужна для отчётов и админки
        Task<IReadOnlyList<Announcement>> GetAllAsync(CancellationToken ct = default);
        // Используется для очистки устаревших объявлений
        Task<IReadOnlyList<Announcement>> GetOlderThanAsync(DateTime date, CancellationToken ct = default);
        // Массовое удаление при очистке, чтобы не удалять по одному
        Task DeleteRangeAsync(IEnumerable<Announcement> entities, CancellationToken ct = default);
    }
}
