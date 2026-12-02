using AnnouncementBot.Domain.Entities;
using AnnouncementBot.Domain.Enums;
using AnnouncementBot.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AnnouncementBot.Infrastructure.Persistence.Repositories;

public class DeliveryStatusRepository : IDeliveryStatusRepository
{
    private readonly AppDbContext _context;

    public DeliveryStatusRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DeliveryStatus?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.DeliveryStatuses.FirstOrDefaultAsync(d => d.Id == id, ct);

    public async Task<IReadOnlyList<DeliveryStatus>> ClaimBatchAsync(
        int maxRetryCount,
        TimeSpan lockLease,
        int batchSize,
        DateTime attemptedBefore,
        CancellationToken ct = default)
    {
        // Кандидаты читаются без трекинга: дальше их захват выполняется одним атомарным UPDATE
        var candidateIds = await _context.DeliveryStatuses
            .AsNoTracking()
            .Where(d => (d.Status == DeliverySentStatus.Pending || d.Status == DeliverySentStatus.Failed)
                && d.RetryCount < maxRetryCount
                && (d.LockedUntil == null || d.LockedUntil <= DateTime.UtcNow)
                && (d.LastAttemptAt == null || d.LastAttemptAt < attemptedBefore))
            .OrderBy(d => d.LastAttemptAt)
            .ThenBy(d => d.Id)
            .Select(d => d.Id)
            .Take(batchSize)
            .ToListAsync(ct);

        if (candidateIds.Count == 0)
            return Array.Empty<DeliveryStatus>();

        var now = DateTime.UtcNow;
        var lockToken = Guid.NewGuid();
        var lockedUntil = now.Add(lockLease);

        // Условия повторяются в UPDATE: между SELECT и захватом другой экземпляр мог успеть забрать строку
        await _context.DeliveryStatuses
            .Where(d => candidateIds.Contains(d.Id)
                && (d.Status == DeliverySentStatus.Pending || d.Status == DeliverySentStatus.Failed)
                && d.RetryCount < maxRetryCount
                && (d.LockedUntil == null || d.LockedUntil <= now)
                && (d.LastAttemptAt == null || d.LastAttemptAt < attemptedBefore))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(d => d.LockToken, lockToken)
                .SetProperty(d => d.LockedUntil, lockedUntil), ct);

        // Токен уникален для захвата, поэтому в выборку попадут только реально занятые этим воркером строки
        return await _context.DeliveryStatuses
            .Where(d => d.LockToken == lockToken)
            .ToListAsync(ct);
    }
    public async Task<IReadOnlyList<DeliveryStatus>> GetWithErrorCodeAsync(int errorCode, CancellationToken ct = default) 
        // Выборка по коду ошибки нужна для диагностики: например, найти всех, кому Telegram ответил 403
        => await _context.DeliveryStatuses
        .Where(d => ( d.ErrorStatus == (DeliveryErrorStatus)errorCode))
        .ToListAsync(ct);

    public async Task<IReadOnlyList<DeliveryStatus>> GetByAnnouncementIdAsync(Guid announcementId, CancellationToken ct = default)
        => await _context.DeliveryStatuses
            .Where(d => d.AnnouncementId == announcementId)
            .ToListAsync(ct);

    public async Task AddAsync(DeliveryStatus entity, CancellationToken ct = default)
        => await _context.DeliveryStatuses.AddAsync(entity, ct);

    public async Task AddRangeAsync(IEnumerable<DeliveryStatus> statuses, CancellationToken ct = default)
        // Пакетная вставка одним вызовом: при рассылке на категорию статусов много, поштучный Add был бы дороже
        => await _context.DeliveryStatuses.AddRangeAsync(statuses, ct);

    public Task UpdateAsync(DeliveryStatus entity, CancellationToken ct = default)
    {
        _context.DeliveryStatuses.Update(entity);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(DeliveryStatus entity, CancellationToken ct = default)
    {
        _context.DeliveryStatuses.Remove(entity);
        return Task.CompletedTask;
    }
}