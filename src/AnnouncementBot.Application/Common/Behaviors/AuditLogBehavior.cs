using MediatR;
using AnnouncementBot.Domain.Interfaces;
using AnnouncementBot.Domain.Entities;
using AnnouncementBot.Application.Common.Interfaces;

namespace AnnouncementBot.Application.Common.Behaviors;

public class AuditLogBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public AuditLogBehavior(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        // Аудит пишется только после успешного handler: при исключении запись не создаётся
        var response = await next();

        if (request is not IAuditableRequest auditableRequest)
            return response;

        // Условный аудит нужен для идемпотентных операций, где запись имеет смысл только при фактическом изменении
        if (request is IConditionalAudit conditional && !conditional.ShouldAudit(response))
            return response;

        // Для команд создания ID известен только из ответа, поэтому берём его оттуда
        var entityId = response is Guid guid
            ? guid.ToString()
            : auditableRequest.GetEntityId();

        // Одно действие toggle превращается в два события журнала в зависимости от нового состояния
        var actionName = response is bool subscribed && auditableRequest.ActionName == "SubscriptionToggled"
            ? (subscribed ? "CategorySubscribed" : "CategoryUnsubscribed")
            : auditableRequest.ActionName;

        var log = new AuditLog(
            auditableRequest.ActorId,
            actionName,
            auditableRequest.EntityName,
            entityId,
            auditableRequest.Details);

        // Сохраняем отдельно: изменения handler уже закоммичены, и сбой аудита не откатит саму операцию
        await _unitOfWork.AuditLogs.AddAsync(log, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return response;
    }
}
