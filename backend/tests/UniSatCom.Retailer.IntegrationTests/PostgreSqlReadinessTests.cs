using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using UniSatCom.Retailer.Infrastructure;

namespace UniSatCom.Retailer.IntegrationTests;

public sealed class PostgreSqlReadinessTests
{
    [SkipIfMissingPostgreSqlFact]
    public async Task ConfiguredDatabaseReadinessReportsHealthyOnlyAfterQuerySucceeds()
    {
        var connection = Environment.GetEnvironmentVariable("UNISATCOM_TEST_POSTGRES_CONNECTION")!;
        var settings = new DatabaseOptions { Environment = "Testing", ConnectionString = connection };
        var validation = new DatabaseOptionsValidator().Validate(Options.DefaultName, settings);
        Assert.True(validation.Succeeded, string.Join("; ", validation.Failures ?? []));

        var check = new PostgreSqlReadinessCheck(Options.Create(settings));
        var result = await check.CheckHealthAsync(new HealthCheckContext());
        Assert.Equal(HealthStatus.Healthy, result.Status);
    }
}
