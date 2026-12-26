using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Npgsql;

namespace UniSatCom.Retailer.Infrastructure;

public sealed class DatabaseOptions
{
    public const string SectionName = "Database";
    public string Environment { get; set; } = string.Empty;
    public string ConnectionString { get; set; } = string.Empty;
}

public sealed class DatabaseOptionsValidator : IValidateOptions<DatabaseOptions>
{
    public ValidateOptionsResult Validate(string? name, DatabaseOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.ConnectionString))
            return ValidateOptionsResult.Fail("Database:ConnectionString is required for the selected environment.");
        if (options.ConnectionString.Contains('<') || options.ConnectionString.Contains('>') ||
            options.ConnectionString.Contains("placeholder", StringComparison.OrdinalIgnoreCase) ||
            options.ConnectionString.Contains("change-this-value", StringComparison.OrdinalIgnoreCase) ||
            options.ConnectionString.Contains("synthetic-test-value", StringComparison.OrdinalIgnoreCase) ||
            options.ConnectionString.Contains("disposable-ci-only-password", StringComparison.OrdinalIgnoreCase) ||
            options.ConnectionString.Contains("local-test-only-change-this-value", StringComparison.OrdinalIgnoreCase) ||
            options.ConnectionString.Contains("local-only-change-this-value", StringComparison.OrdinalIgnoreCase) ||
            options.ConnectionString.Contains("example-password", StringComparison.OrdinalIgnoreCase))
            return ValidateOptionsResult.Fail("Database:ConnectionString contains a placeholder value.");

        NpgsqlConnectionStringBuilder connection;
        try
        {
            connection = new NpgsqlConnectionStringBuilder(options.ConnectionString);
        }
        catch (ArgumentException)
        {
            return ValidateOptionsResult.Fail("Database:ConnectionString is invalid.");
        }

        if (string.IsNullOrWhiteSpace(connection.Host) || string.IsNullOrWhiteSpace(connection.Database) ||
            string.IsNullOrWhiteSpace(connection.Username) || string.IsNullOrWhiteSpace(connection.Password))
            return ValidateOptionsResult.Fail("Database connection must specify host, database, username and password.");

        var isDevelopment = options.Environment.Equals("Development", StringComparison.OrdinalIgnoreCase);
        var isTesting = options.Environment.Equals("Testing", StringComparison.OrdinalIgnoreCase);
        if (!isDevelopment && !isTesting)
            return ValidateOptionsResult.Fail("Only Development and Testing database connections are enabled in this foundation build.");

        var loopback = IPAddress.TryParse(connection.Host, out var address)
            ? IPAddress.IsLoopback(address)
            : connection.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase);
        if (!loopback)
            return ValidateOptionsResult.Fail("Development and Testing databases must use loopback hosts.");
        if (isDevelopment && (connection.Database != "unisatcom_dev" || connection.Port != 55433))
            return ValidateOptionsResult.Fail("Development must target the dedicated unisatcom_dev database on port 55433.");
        if (isTesting && (connection.Database != "unisatcom_test" || connection.Port != 55434))
            return ValidateOptionsResult.Fail("Testing must target the disposable unisatcom_test database on port 55434.");

        return ValidateOptionsResult.Success;
    }
}

public sealed class PostgreSqlReadinessCheck(IOptions<DatabaseOptions> options) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new NpgsqlConnection(options.Value.ConnectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = new NpgsqlCommand("SELECT 1", connection);
            await command.ExecuteScalarAsync(cancellationToken);
            return HealthCheckResult.Healthy("Configured development/test PostgreSQL connection succeeded.");
        }
        catch (Exception exception) when (exception is NpgsqlException or TimeoutException or OperationCanceledException)
        {
            return HealthCheckResult.Unhealthy("Configured development/test PostgreSQL is unavailable.");
        }
    }
}

public static class DatabaseRegistration
{
    public static IServiceCollection AddDevelopmentDatabase(this IServiceCollection services, IConfiguration configuration, string environmentName)
    {
        if (environmentName is not ("Development" or "Testing"))
            throw new InvalidOperationException("Foundation database registration is restricted to Development and Testing.");

        services.AddSingleton<IValidateOptions<DatabaseOptions>, DatabaseOptionsValidator>();
        services.AddOptions<DatabaseOptions>()
            .Configure(options =>
            {
                options.Environment = environmentName;
                options.ConnectionString = configuration.GetConnectionString(environmentName) ?? string.Empty;
            })
            .ValidateOnStart();
        services.AddHealthChecks().AddCheck<PostgreSqlReadinessCheck>("postgresql", tags: ["ready"]);
        services.AddDbContext<UniSatComDbContext>((provider, dbOptions) =>
        {
            var settings = provider.GetRequiredService<IOptions<DatabaseOptions>>().Value;
            dbOptions.UseNpgsql(settings.ConnectionString, npgsql => npgsql.MigrationsAssembly(typeof(UniSatComDbContext).Assembly.FullName));
        });
        return services;
    }
}
