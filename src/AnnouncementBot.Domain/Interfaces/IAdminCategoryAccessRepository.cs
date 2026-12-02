using AnnouncementBot.Domain.Entities;

namespace AnnouncementBot.Domain.Interfaces
{
    public interface IAdminCategoryAccessRepository
    {
        // Доступ выдаётся и снимается отдельными записями, поэтому методов обновления нет
        // Список категорий админа нужен для проверки его прав
        Task<IReadOnlyList<AdminCategoryAccess>> GetByAdminIdAsync(long adminId, CancellationToken ct = default);
        Task AddAsync(AdminCategoryAccess entity, CancellationToken ct = default);
        Task DeleteAsync(AdminCategoryAccess entity, CancellationToken ct = default);
        // Проверка доступа без загрузки записи
        Task<bool> ExistsAsync (long adminId, Guid categoryId, CancellationToken ct = default);
    }
}
