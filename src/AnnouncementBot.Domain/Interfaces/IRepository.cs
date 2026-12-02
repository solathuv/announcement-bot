namespace AnnouncementBot.Domain.Interfaces
{
    // Базовый контракт для сущностей с одним ключом, чтобы не дублировать CRUD в каждом репозитории
    public interface IRepository<TEntity, TId>
    {
        Task<TEntity?> GetByIdAsync(TId id, CancellationToken ct = default);
        Task AddAsync(TEntity entity, CancellationToken ct = default);
        Task UpdateAsync(TEntity entity, CancellationToken ct = default);
        Task DeleteAsync(TEntity entity, CancellationToken ct = default);
    }
}
