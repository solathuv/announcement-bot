using Npgsql;

namespace AnnouncementBot.Infrastructure.Configuration;

// Параметры подключения хранятся по отдельности, чтобы их можно было задавать
// через переменные окружения (DatabaseConfiguration__Password) и User Secrets.
public sealed record DatabaseConfiguration
{
    public const string SectionName = "DatabaseConfiguration";
    public const int DefaultPort = 5432;

    public string Host { get; init; } = string.Empty;
    public int Port { get; init; } = DefaultPort;
    public string Database { get; init; } = string.Empty;
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;

    // Prefer подходит для локальной разработки, в production валидатор требует VerifyCA/VerifyFull.
    public SslMode SslMode { get; init; } = SslMode.Prefer;

    public int ConnectionTimeoutSeconds { get; init; } = 15;
    public int CommandTimeoutSeconds { get; init; } = 30;
    public bool Pooling { get; init; } = true;

    // Автоматические миграции при старте выключены: схему меняет только явный запуск или Development.
    public bool ApplyMigrationsOnStartup { get; init; }

    // Строка собирается только через NpgsqlConnectionStringBuilder, без конкатенации:
    // так параметры корректно экранируются, а набор поддерживаемых настроек остаётся явным.
    public string ToConnectionString()
    {
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = Host,
            Port = Port,
            Database = Database,
            Username = Username,
            Password = Password,
            Timeout = ConnectionTimeoutSeconds,
            CommandTimeout = CommandTimeoutSeconds,
            Pooling = Pooling,
            SslMode = SslMode,
            ApplicationName = "announcement-bot"
        };

        return builder.ConnectionString;
    }
}
