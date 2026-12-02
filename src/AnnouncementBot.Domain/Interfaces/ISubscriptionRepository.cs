using AnnouncementBot.Domain.Entities;

namespace AnnouncementBot.Domain.Interfaces
{
    public interface ISubscriptionRepository
    {
        // Список подписок пользователя нужен для адресной рассылки
        Task<IReadOnlyList<Subscription>> GetByUserIdAsync(long userId, CancellationToken ct = default);
        // Обратная выборка подписчиков категории нужна при отправке по категории
        Task<IReadOnlyList<Subscription>> GetByCategoryIdAsync(Guid categoryId, CancellationToken ct = default);
        // Составной ключ нужен, чтобы найти конкретную подписку для удаления
        Task<Subscription?> GetByUserAndCategoryAsync(long userId, Guid categoryId, CancellationToken ct = default);
        Task AddAsync(Subscription entity, CancellationToken ct = default);
        Task DeleteAsync(Subscription entity, CancellationToken ct = default);
        // Проверка перед добавлением не даёт создать дубликат подписки
        Task<bool> ExistsAsync (long userId, Guid categoryId, CancellationToken ct = default);
    }
}
