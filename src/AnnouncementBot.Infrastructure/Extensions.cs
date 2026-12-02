using AnnouncementBot.Domain.Interfaces;
using AnnouncementBot.Infrastructure.BackgroundServices;
using AnnouncementBot.Infrastructure.Configuration;
using AnnouncementBot.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AnnouncementBot.Infrastructure;

public static class Extensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        // Настройки бота отдаются через IOptions, чтобы воркеры и хендлеры не зависели от IConfiguration напрямую
        services.Configure<BotConfiguration>(
            configuration.GetSection(BotConfiguration.SectionName));

        services.Configure<SuperAdminConfiguration>(
            configuration.GetSection(SuperAdminConfiguration.SectionName));

        // Конфигурация проверяется до создания DbContext: пустые, placeholder-значения
        // и небезопасный SSL-режим должны останавливать запуск, а не всплывать при первом запросе.
        var databaseConfiguration = configuration
            .GetSection(DatabaseConfiguration.SectionName)
            .Get<DatabaseConfiguration>()
            ?? throw new InvalidOperationException(
                $"Секция {DatabaseConfiguration.SectionName} не найдена. Задайте параметры подключения к PostgreSQL.");

        DatabaseConfigurationValidator.ValidateOrThrow(
            databaseConfiguration,
            environment.IsProduction());

        // Синглтон нужен точке входа для чтения ApplyMigrationsOnStartup; сама конфигурация неизменяема.
        services.AddSingleton(databaseConfiguration);

        // AddDbContext регистрирует контекст как scoped: DbContext не потокобезопасен и должен жить в границах одной операции.
        // Строка подключения уже проверена и собрана через NpgsqlConnectionStringBuilder.
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(databaseConfiguration.ToConnectionString()));

        // UnitOfWork обязан быть scoped: он делит контекст с репозиториями, иначе SaveChanges уйдёт в другой экземпляр
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Воркеры живут всё время работы приложения и сами открывают scope на цикл, поэтому регистрируются как hosted services
        services.AddHostedService<AnnouncementDeliveryWorker>();
        services.AddHostedService<AnnouncementCleanerWorker>();

        return services;
    }
}
