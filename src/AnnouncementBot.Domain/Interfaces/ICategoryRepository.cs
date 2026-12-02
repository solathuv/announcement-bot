using AnnouncementBot.Domain.Entities;

namespace AnnouncementBot.Domain.Interfaces
{
    public interface ICategoryRepository : IRepository<Category, Guid>
    {
        // Имя категории — естественный ключ для проверки уникальности
        Task<Category?> GetByNameAsync(string name, CancellationToken ct = default);
        // Проверка перед созданием не даёт завести дубликат
        Task<bool> ExistsAsync(string name, CancellationToken ct = default);
        // Справочник категорий нужен целиком для выбора и админки
        Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken ct = default);

    }
}
