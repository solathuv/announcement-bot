using FluentValidation;
using MediatR;

namespace AnnouncementBot.Application.Common.Behaviors;

public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        // Валидация в pipeline, чтобы handler не смешивал проверку формата с бизнес-логикой
        if (_validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);

            // Все валидаторы запускаются параллельно, чтобы вернуть сразу все ошибки, а не первую
            var validationResults = await Task.WhenAll(
                _validators.Select(v => v.ValidateAsync(context, ct))
            );

            var failures = validationResults
                .SelectMany(r => r.Errors)
                .Where(f => f != null)
                .ToList();

            if (failures.Count > 0)
            {
                // Исключение прерывает pipeline: handler и аудит не выполняются, невалидный запрос не оставит следов
                throw new ValidationException(failures);
            }
        }

        return await next();
    }
}
