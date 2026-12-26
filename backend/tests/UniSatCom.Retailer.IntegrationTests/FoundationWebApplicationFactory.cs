using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace UniSatCom.Retailer.IntegrationTests;

public sealed class FoundationWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Portal:AllowedOrigins:0"] = "http://localhost:5173",
                ["ConnectionStrings:Testing"] = "Host=127.0.0.1;Port=55434;Database=unisatcom_test;Username=unisatcom_test;Password=isolated-api-test-random-7f4a2c9d;Include Error Detail=false"
            });
        });
    }
}
