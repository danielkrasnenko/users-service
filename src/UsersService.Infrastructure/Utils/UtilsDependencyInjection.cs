using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Services.AppClock.DependencyInjection;
using SharedKernel.Services.BasicJwtAuthService;
using SharedKernel.Services.HttpService.DependencyInjection;
using SharedKernel.Services.UserAccessor.DependencyInjection;
using SharedKernel.Utils.UnauthorizedExceptionFactory;
using UsersService.Core.MessageBus.MessageDispatching;
using UsersService.Core.Utils.AppleAuthService;
using UsersService.Core.Utils.ExternalAuthServicesManager;
using UsersService.Core.Utils.FacebookAuthService;
using UsersService.Core.Utils.GoogleAuthService;
using UsersService.Core.Utils.JwtAuthService;
using UsersService.Infrastructure.Utils.MessageBus.MessageDispatching;

namespace UsersService.Infrastructure.Utils;

public static class UtilsDependencyInjection
{
    public static void AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddHttpService();

        services.AddUserAccessor();

        services.AddAppClock();

        services.AddScoped<IBasicJwtAuthService, JwtAuthService.JwtAuthService>();

        services.AddScoped<IJwtAuthService, JwtAuthService.JwtAuthService>();

        services.AddScoped<IUnauthorizedExceptionFactory, UnauthorizedExceptionFactory.UnauthorizedExceptionFactory>();

        services.AddScoped<IAppleAuthService, Utils.AppleAuthService.AppleAuthService>();

        services.AddScoped<IFacebookAuthService, Utils.FacebookAuthService.FacebookAuthService>();

        services.AddScoped<IGoogleAuthService, Utils.GoogleAuthService.GoogleAuthService>();

        services.AddScoped<IExternalAuthServicesManager, ExternalAuthServicesManager.ExternalAuthServicesManager>();

        services.AddScoped<IMessageRequester, MessageRequester>();

        services.AddScoped<IMessagePublisher, MessagePublisher>();

        services.AddScoped<IMessageSender, MessageSender>();
    }
}