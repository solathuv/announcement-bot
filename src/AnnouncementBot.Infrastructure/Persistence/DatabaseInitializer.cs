using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AnnouncementBot.Infrastructure.Persistence;

// Проверка доступности БД и применение миграций вынесены из Program,
// чтобы точка входа не зависела от EF Core напрямую.
public static class DatabaseInitializer
{
    public static async Task CheckConnectionAsync(
        IServiceProvider services,
        ILogger logger,
        CancellationToken ct = default)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        try
        {
            await dbContext.Database.ExecuteSqlRawAsync("SELECT 1", ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // В сообщении Npgsql нет пароля, но полную строку подключения всё равно не логируем.
            logger.LogCritical(
                "Не удалось подключиться к PostgreSQL: {Reason}. Проверьте DatabaseConfiguration.",
                ex.Message);

            throw new InvalidOperationException(
                "База данных недоступна. Проверьте параметры DatabaseConfiguration и доступность сервера.",
                ex);
        }
    }

    public static async Task MigrateAsync(
        IServiceProvider services,
        ILogger logger,
        CancellationToken ct = default)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        logger.LogInformation("Применение миграций базы данных...");
        await dbContext.Database.MigrateAsync(ct);
        logger.LogInformation("Миграции базы данных применены.");
    }
}
