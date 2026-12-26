using Microsoft.Extensions.Options;
using UniSatCom.Retailer.Api;
using UniSatCom.Retailer.Infrastructure;

namespace UniSatCom.Retailer.UnitTests;

public sealed class ConfigurationValidationTests
{
    [Fact]
    public void RejectsPlaceholderDatabaseConnection()
    {
        var result = new DatabaseOptionsValidator().Validate(Options.DefaultName, new DatabaseOptions
        {
            Environment = "Development",
            ConnectionString = "Host=<db-host>;Port=55433;Database=unisatcom_dev;Username=dev;Password=<secret>"
        });
        Assert.True(result.Failed);
    }

    [Fact]
    public void RejectsSyntheticDevelopmentPassword()
    {
        var result = new DatabaseOptionsValidator().Validate(Options.DefaultName, new DatabaseOptions
        {
            Environment = "Development",
            ConnectionString = "Host=127.0.0.1;Port=55433;Database=unisatcom_dev;Username=unisatcom_dev;Password=local-only-change-this-value"
        });
        Assert.True(result.Failed);
    }

    [Fact]
    public void RejectsNonLoopbackDevelopmentDatabase()
    {
        var result = new DatabaseOptionsValidator().Validate(Options.DefaultName, new DatabaseOptions
        {
            Environment = "Development",
            ConnectionString = "Host=db.example.invalid;Port=55433;Database=unisatcom_dev;Username=dev;Password=dev-unit-test-9f7c2a1b"
        });
        Assert.True(result.Failed);
    }

    [Fact]
    public void AcceptsDedicatedLoopbackDevelopmentConnectionWithoutOpeningIt()
    {
        var result = new DatabaseOptionsValidator().Validate(Options.DefaultName, new DatabaseOptions
        {
            Environment = "Development",
            ConnectionString = "Host=127.0.0.1;Port=55433;Database=unisatcom_dev;Username=unisatcom_dev;Password=dev-unit-test-9f7c2a1b"
        });
        Assert.True(result.Succeeded);
    }

    [Fact]
    public void RejectsProductionEnvironmentInFoundation()
    {
        var result = new DatabaseOptionsValidator().Validate(Options.DefaultName, new DatabaseOptions
        {
            Environment = "Production",
            ConnectionString = "Host=db.example.invalid;Database=unisatcom;Username=app;Password=dev-unit-test-9f7c2a1b;SSL Mode=VerifyFull"
        });
        Assert.True(result.Failed);
    }

    [Fact]
    public void RejectsOriginWithPathOrCredentials()
    {
        var result = new PortalOptionsValidator().Validate(Options.DefaultName, new PortalOptions
        {
            AllowedOrigins = ["https://user@retail.example.invalid/path"]
        });
        Assert.True(result.Failed);
    }

    [Fact]
    public void RejectsNonLoopbackHttpOrigin()
    {
        var result = new PortalOptionsValidator().Validate(Options.DefaultName, new PortalOptions
        {
            AllowedOrigins = ["http://retail.example.invalid"]
        });
        Assert.True(result.Failed);
    }

    [Fact]
    public void AcceptsExactLocalDevelopmentOrigin()
    {
        var result = new PortalOptionsValidator().Validate(Options.DefaultName, new PortalOptions
        {
            AllowedOrigins = ["http://localhost:5173"]
        });
        Assert.True(result.Succeeded);
    }
}
