using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using AnnouncementBot.Application.Common.Behaviors;

namespace AnnouncementBot.Application;

public static class Extensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(Extensions).Assembly;

        services.AddMediatR(configuration =>
        {
            // Handler'ы находятся по сборке, чтобы не перечислять их вручную при добавлении новых команд
            configuration.RegisterServicesFromAssembly(assembly);
            // Валидация регистрируется первой, чтобы невалидный запрос не дошёл до handler и аудита
            configuration.AddOpenBehavior(typeof(ValidationBehavior<,>));
            // Аудит идёт после валидации и срабатывает только для успешно прошедших запросов
            configuration.AddOpenBehavior(typeof(AuditLogBehavior<,>));
        });

        // Валидаторы лежат в этой же сборке, поэтому подключаются сканированием, а не вручную
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}