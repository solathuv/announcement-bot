using AnnouncementBot.Domain.Entities;

namespace AnnouncementBot.Domain.Interfaces
{
    public interface IUserRepository : IRepository<User, long>
    {
        // Имя нужно для поиска до авторизации, когда Id пользователя ещё неизвестен
        Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default);
        // Проверка существования дешевле загрузки сущности целиком
        Task<bool> ExistsAsync(long id, CancellationToken ct = default);
        // Выборка по роли нужна для рассылки уведомлений администраторам
        Task<IReadOnlyList<User>> GetAllAdminsAsync(CancellationToken ct = default);
    }
}
