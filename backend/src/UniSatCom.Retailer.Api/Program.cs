using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using UniSatCom.Retailer.Api;
using UniSatCom.Retailer.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddJsonConsole(options => options.IncludeScopes = true);
builder.Services.AddSingleton<IValidateOptions<PortalOptions>, PortalOptionsValidator>();
builder.Services.AddOptions<PortalOptions>()
    .Bind(builder.Configuration.GetSection(PortalOptions.SectionName))
    .ValidateOnStart();
builder.Services.AddOpenApi();

if (builder.Environment.IsDevelopment() || builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddDevelopmentDatabase(builder.Configuration, builder.Environment.EnvironmentName);
}
else
{
    throw new InvalidOperationException("Only Development and Testing environments are enabled in this foundation build.");
}

builder.Services.AddHealthChecks().AddCheck("live", () => HealthCheckResult.Healthy(), tags: ["live"]);
builder.Services.AddCors(options => options.AddPolicy("Portal", policy =>
    policy.WithOrigins(builder.Configuration.GetSection("Portal:AllowedOrigins").Get<string[]>() ?? [])
        .WithMethods("GET", "HEAD", "OPTIONS")
        .AllowAnyHeader()));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<FoundationExceptionHandler>();

var app = builder.Build();
app.UseExceptionHandler();
app.UseCors("Portal");
app.UseHttpsRedirection();
app.Use(async (context, next) =>
{
    context.Response.Headers.XContentTypeOptions = "nosniff";
    context.Response.Headers.XFrameOptions = "DENY";
    context.Response.Headers["Referrer-Policy"] = "no-referrer";
    await next();
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/health/live", () => Results.Ok(new { status = "healthy" })).WithName("Liveness");
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"),
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        var result = JsonSerializer.Serialize(new
        {
            status = report.Status.ToString().ToLowerInvariant(),
            checks = report.Entries.ToDictionary(entry => entry.Key, entry => new { status = entry.Value.Status.ToString().ToLowerInvariant() })
        });
        await context.Response.WriteAsync(result);
    }
}).WithName("Readiness");
app.MapGet("/api/v1/system/status", (IHostEnvironment environment) =>
    Results.Ok(new { application = "UNISATCOM Retailer Partner Network", environment = environment.EnvironmentName, businessFeaturesEnabled = false }))
    .RequireCors("Portal")
    .WithName("FoundationStatus");

app.Run();

public partial class Program;
