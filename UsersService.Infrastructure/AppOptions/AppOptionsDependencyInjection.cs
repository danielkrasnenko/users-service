using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace UsersService.Infrastructure.AppOptions;

/// <summary>
/// Adding app settings to DI Container
/// </summary>
public static class AppOptionsDependencyInjection
{
    public static void AddAppSettings(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions();

        services.Configure<JwtAuthSettings>(configuration.GetSection(JwtAuthSettings.JwtAuth));

        services.Configure<RabbitMqSettings>(configuration.GetSection(RabbitMqSettings.RabbitMq));
    }
}