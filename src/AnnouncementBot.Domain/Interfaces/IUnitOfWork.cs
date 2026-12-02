namespace AnnouncementBot.Domain.Interfaces;

public interface IUnitOfWork
{
    // Агрегирует репозитории, чтобы все операции в одной транзакции шли через общий контекст
    IUserRepository Users { get; }
    ICategoryRepository Categories { get; }
    IAdminCategoryAccessRepository AdminCategoryAccesses { get; }
    ISubscriptionRepository Subscriptions { get; }
    ITemplateRepository Templates { get; }
    IAnnouncementRepository Announcements { get; }
    IDeliveryStatusRepository DeliveryStatuses { get; }
    IAdminRequestRepository AdminRequests { get; }
    IAuditLogRepository AuditLogs { get; }

    // Репозитории копят изменения, а фиксирует их один вызов, чтобы сохранить атомарность
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}