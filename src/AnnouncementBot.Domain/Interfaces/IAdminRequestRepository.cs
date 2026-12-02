using AnnouncementBot.Domain.Entities;

namespace AnnouncementBot.Domain.Interfaces
{
    public interface IAdminRequestRepository : IRepository<AdminRequest, Guid>
    {
        // Очередь на рассмотрение с ограничением, чтобы не тянуть всю таблицу
        Task<IReadOnlyList<AdminRequest>> GetPendingAsync(int limit = 30, CancellationToken ct = default);
        // Пользователь видит историю своих заявок
        Task<IReadOnlyList<AdminRequest>> GetByRequesterIdAsync(long requesterId, CancellationToken ct = default);
    }
}
