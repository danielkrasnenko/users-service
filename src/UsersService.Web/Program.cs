using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Serilog;
using UsersService.Infrastructure.Persistence;
using UsersService.Web;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("secrets.json", true);

Startup.ConfigureServices(builder.Services, builder.Configuration, builder.Environment);

builder.Host.UseSerilog((context, configuration) => configuration.ReadFrom.Configuration(context.Configuration));

var app = builder.Build();

Startup.Configure(app);

app.MapControllers();

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = healthCheck => healthCheck.Tags.Contains("ready")
});

app.MapHealthChecks("/health/live", new HealthCheckOptions());

await AppDbInitializer.InitializeAsync(app.Services);

app.Run();