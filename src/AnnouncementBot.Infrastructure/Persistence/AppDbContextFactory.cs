using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AnnouncementBot.Infrastructure.Persistence;

// Фабрика нужна только для dotnet ef: миграции строятся без запуска телеграм-бота и чтения боевых настроек
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        // Строка подключения намеренно не читается из appsettings: для генерации миграций достаточно схемы, а не живой БД.
        // Пароль не хранится в исходниках: design-time подключение задаётся только через переменную окружения.
        var connectionString = Environment.GetEnvironmentVariable("ANNOUNCEMENT_BOT_CONNECTION")
            ?? throw new InvalidOperationException(
                "Для команд dotnet ef задайте строку подключения через переменную окружения ANNOUNCEMENT_BOT_CONNECTION.");

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new AppDbContext(options);
    }
}
