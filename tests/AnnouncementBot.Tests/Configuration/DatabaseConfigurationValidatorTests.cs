using AnnouncementBot.Infrastructure.Configuration;
using Npgsql;
using Xunit;

namespace AnnouncementBot.Tests.Configuration;

public class DatabaseConfigurationValidatorTests
{
    private static DatabaseConfiguration ValidConfiguration() => new()
    {
        Host = "db.internal",
        Port = 5432,
        Database = "announcement_bot",
        Username = "announcement_bot",
        Password = "S3cure!Passw0rd",
        SslMode = SslMode.Prefer,
        ConnectionTimeoutSeconds = 15,
        CommandTimeoutSeconds = 30
    };

    [Fact]
    public void Validate_AllRequiredValuesSet_ReturnsNoErrors()
    {
        var errors = DatabaseConfigurationValidator.Validate(ValidConfiguration());

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData(nameof(DatabaseConfiguration.Host))]
    [InlineData(nameof(DatabaseConfiguration.Database))]
    [InlineData(nameof(DatabaseConfiguration.Username))]
    [InlineData(nameof(DatabaseConfiguration.Password))]
    public void Validate_MissingRequiredValue_ReturnsError(string propertyName)
    {
        var configuration = ValidConfiguration();

        configuration = propertyName switch
        {
            nameof(DatabaseConfiguration.Host) => configuration with { Host = "" },
            nameof(DatabaseConfiguration.Database) => configuration with { Database = "" },
            nameof(DatabaseConfiguration.Username) => configuration with { Username = "" },
            nameof(DatabaseConfiguration.Password) => configuration with { Password = "" },
            _ => throw new ArgumentOutOfRangeException(nameof(propertyName))
        };

        var errors = DatabaseConfigurationValidator.Validate(configuration);

        Assert.Contains(errors, error => error.StartsWith(propertyName, StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(nameof(DatabaseConfiguration.Host))]
    [InlineData(nameof(DatabaseConfiguration.Database))]
    [InlineData(nameof(DatabaseConfiguration.Username))]
    [InlineData(nameof(DatabaseConfiguration.Password))]
    public void Validate_WhitespaceRequiredValue_ReturnsError(string propertyName)
    {
        var configuration = ValidConfiguration();

        configuration = propertyName switch
        {
            nameof(DatabaseConfiguration.Host) => configuration with { Host = "   " },
            nameof(DatabaseConfiguration.Database) => configuration with { Database = "\t" },
            nameof(DatabaseConfiguration.Username) => configuration with { Username = "  " },
            nameof(DatabaseConfiguration.Password) => configuration with { Password = "\t " },
            _ => throw new ArgumentOutOfRangeException(nameof(propertyName))
        };

        var errors = DatabaseConfigurationValidator.Validate(configuration);

        Assert.Contains(errors, error => error.StartsWith(propertyName, StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(65536)]
    public void Validate_PortOutOfRange_ReturnsError(int port)
    {
        var configuration = ValidConfiguration() with { Port = port };

        var errors = DatabaseConfigurationValidator.Validate(configuration);

        Assert.Contains(errors, error => error.StartsWith("Port", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("your_password")]
    [InlineData("change_me")]
    [InlineData("changeme")]
    [InlineData("placeholder")]
    [InlineData("example")]
    public void Validate_PlaceholderPassword_ReturnsError(string password)
    {
        var configuration = ValidConfiguration() with { Password = password };

        var errors = DatabaseConfigurationValidator.Validate(configuration);

        Assert.Contains(errors, error => error.StartsWith("Password", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_PlaceholderHost_ReturnsError()
    {
        var configuration = ValidConfiguration() with { Host = "your_database_host" };

        var errors = DatabaseConfigurationValidator.Validate(configuration);

        Assert.Contains(errors, error => error.StartsWith("Host", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ProductionWithoutCertificateVerification_ReturnsError()
    {
        var configuration = ValidConfiguration() with { SslMode = SslMode.Require };

        var errors = DatabaseConfigurationValidator.Validate(configuration, isProduction: true);

        Assert.Contains(errors, error => error.StartsWith("SslMode", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ProductionWithCertificateVerification_ReturnsNoErrors()
    {
        var configuration = ValidConfiguration() with { SslMode = SslMode.VerifyFull };

        var errors = DatabaseConfigurationValidator.Validate(configuration, isProduction: true);

        Assert.Empty(errors);
    }

    [Fact]
    public void ValidateOrThrow_InvalidConfiguration_ThrowsWithoutLeakingPassword()
    {
        var configuration = ValidConfiguration() with { Host = "", Password = "super-secret-value" };

        var exception = Assert.Throws<InvalidOperationException>(
            () => DatabaseConfigurationValidator.ValidateOrThrow(configuration));

        Assert.DoesNotContain("super-secret-value", exception.Message);
        Assert.DoesNotContain("Host=", exception.Message);
    }
}
