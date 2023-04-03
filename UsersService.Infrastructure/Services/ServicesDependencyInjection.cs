using Microsoft.Extensions.DependencyInjection;
using UsersService.Core.Services.AppClock;
using UsersService.Core.Services.AppleAuthService;
using UsersService.Core.Services.CodeConfirmationService;
using UsersService.Core.Services.ExternalAuthServicesManager;
using UsersService.Core.Services.FacebookAuthService;
using UsersService.Core.Services.GoogleAuthService;
using UsersService.Core.Services.JwtAuthService;
using UsersService.Core.Services.UserAccessor;

namespace UsersService.Infrastructure.Services;

public static class ServicesDependencyInjection
{
    public static void AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped<IAppleAuthService, AppleAuthService.AppleAuthService>();
        
        services.AddScoped<IFacebookAuthService, UsersService.Infrastructure.Services.FacebookAuthService.FacebookAuthService>();

        services.AddScoped<IGoogleAuthService, UsersService.Infrastructure.Services.GoogleAuthService.GoogleAuthService>();
        
        services.AddScoped<IExternalAuthServicesManager, ExternalAuthServicesManager.ExternalAuthServicesManager>();

        services.AddScoped<IJwtAuthService, JwtAuthService.JwtAuthService>();
        
        services.AddScoped<IUserAccessor, UserAccessor.UserAccessor>();

        services.AddSingleton<IAppClock, AppClock.AppClock>();

        services.AddSingleton<ICodeConfirmationService, CodeConfirmationService.CodeConfirmationService>();
    }
}