using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Services.AppClock;
using SharedKernel.Services.UserAccessor;
using UsersService.Core.Utils.AppleAuthService;
using UsersService.Core.Utils.ExternalAuthServicesManager;
using UsersService.Core.Utils.FacebookAuthService;
using UsersService.Core.Utils.GoogleAuthService;
using UsersService.Core.Utils.JwtAuthService;

namespace UsersService.Infrastructure.Utils;

public static class ServicesDependencyInjection
{
    public static void AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped<IAppleAuthService, Utils.AppleAuthService.AppleAuthService>();
        
        services.AddScoped<IFacebookAuthService, Utils.FacebookAuthService.FacebookAuthService>();

        services.AddScoped<IGoogleAuthService, Utils.GoogleAuthService.GoogleAuthService>();

        services.AddScoped<IExternalAuthServicesManager, ExternalAuthServicesManager.ExternalAuthServicesManager>();

        services.AddScoped<IJwtAuthService, JwtAuthService.JwtAuthService>();

        services.AddScoped<IUserAccessor, UserAccessor.UserAccessor>();

        services.AddSingleton<IAppClock, AppClock>();
    }
}