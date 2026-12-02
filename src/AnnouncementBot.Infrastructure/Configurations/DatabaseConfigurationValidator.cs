using Npgsql;

namespace AnnouncementBot.Infrastructure.Configuration;

// Проверяет конфигурацию до создания DbContext, чтобы приложение не стартовало
// с пустыми или placeholder-значениями и не пыталось подключаться к случайной БД.
public static class DatabaseConfigurationValidator
{
    private const int MaxConnectionTimeoutSeconds = 600;
    private const int MaxCommandTimeoutSeconds = 3600;

    private static readonly string[] PlaceholderMarkers =
    [
        "your_", "your-", "change_me", "changeme", "placeholder", "example"
    ];

    public static IReadOnlyList<string> Validate(
        DatabaseConfiguration configuration,
        bool isProduction = false)
    {
        var errors = new List<string>();

        ValidateRequired("Host", configuration.Host, errors);
        ValidateRequired("Database", configuration.Database, errors);
        ValidateRequired("Username", configuration.Username, errors);
        ValidateRequired("Password", configuration.Password, errors);

        ValidateHost(configuration.Host, errors);
        ValidateConnectionPart("Database", configuration.Database, errors);
        ValidateConnectionPart("Username", configuration.Username, errors);

        if (configuration.Port is < 1 or > 65535)
            errors.Add("Port: должен находиться в диапазоне 1–65535.");

        if (configuration.ConnectionTimeoutSeconds is < 1 or > MaxConnectionTimeoutSeconds)
            errors.Add($"ConnectionTimeoutSeconds: должен быть от 1 до {MaxConnectionTimeoutSeconds} секунд.");

        if (configuration.CommandTimeoutSeconds is < 1 or > MaxCommandTimeoutSeconds)
            errors.Add($"CommandTimeoutSeconds: должен быть от 1 до {MaxCommandTimeoutSeconds} секунд.");

        if (!Enum.IsDefined(configuration.SslMode))
            errors.Add("SslMode: указано неизвестное значение SSL-режима.");

        if (isProduction && configuration.SslMode is SslMode.Disable or SslMode.Allow or SslMode.Prefer or SslMode.Require)
        {
            // Require шифрует канал, но не проверяет сертификат сервера.
            errors.Add("SslMode: в production требуется VerifyCA или VerifyFull, иначе сертификат сервера не проверяется.");
        }

        return errors;
    }

    public static void ValidateOrThrow(DatabaseConfiguration configuration, bool isProduction = false)
    {
        var errors = Validate(configuration, isProduction);
        if (errors.Count == 0)
            return;

        throw new InvalidOperationException(
            "Некорректная конфигурация базы данных:" +
            Environment.NewLine +
            " - " + string.Join(Environment.NewLine + " - ", errors) +
            Environment.NewLine +
            "Задайте параметры через переменные окружения DatabaseConfiguration__* " +
            "или .NET User Secrets. Пароль и строка подключения в лог не выводятся.");
    }

    private static void ValidateRequired(string name, string? value, ICollection<string> errors)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            errors.Add($"{name}: обязательный параметр не задан.");
            return;
        }

        if (IsPlaceholder(value))
            errors.Add($"{name}: используется placeholder-значение, задайте реальное значение.");
    }

    private static void ValidateHost(string? host, ICollection<string> errors)
    {
        if (string.IsNullOrWhiteSpace(host))
            return;

        if (host.Any(char.IsWhiteSpace) || host.Contains(';') || host.Contains('=') || host.Contains("://") || host.Contains('/'))
            errors.Add("Host: содержит недопустимые символы. Укажите только имя хоста или IP-адрес.");
    }

    private static void ValidateConnectionPart(string name, string? value, ICollection<string> errors)
    {
        if (string.IsNullOrWhiteSpace(value))
            return;

        if (value.Any(char.IsWhiteSpace) || value.Any(char.IsControl) || value.Contains(';') || value.Contains('='))
            errors.Add($"{name}: содержит недопустимые символы (пробелы, ';' или '=').");
    }

    private static bool IsPlaceholder(string value)
    {
        var normalized = value.Trim().ToLowerInvariant();

        return normalized is "todo" or "password"
            || PlaceholderMarkers.Any(normalized.Contains);
    }
}
