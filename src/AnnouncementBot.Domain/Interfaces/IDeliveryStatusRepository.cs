using AnnouncementBot.Domain.Entities;

namespace AnnouncementBot.Domain.Interfaces
{
    public interface IDeliveryStatusRepository : IRepository<DeliveryStatus, Guid>
    {
        // Атомарно захватывает пачку очереди: аренда не даёт другому экземпляру бота обработать те же строки
        // attemptedBefore отсекает записи, которые уже пытались отправить в текущем цикле
        Task<IReadOnlyList<DeliveryStatus>> ClaimBatchAsync(
            int maxRetryCount,
            TimeSpan lockLease,
            int batchSize,
            DateTime attemptedBefore,
            CancellationToken ct = default);
        // Группировка по коду ошибки нужна для диагностики и повторной обработки
        Task<IReadOnlyList<DeliveryStatus>> GetWithErrorCodeAsync(int errorCode, CancellationToken ct = default);
        // Позволяет увидеть доставку конкретного объявления
        Task<IReadOnlyList<DeliveryStatus>> GetByAnnouncementIdAsync(Guid announcementId, CancellationToken ct = default);
        // Статусы создаются сразу на всех подписчиков, поэтому нужен пакетный метод
        Task AddRangeAsync(IEnumerable<DeliveryStatus> statuses, CancellationToken ct = default);
    }
}
