using System.Reflection;
using MediatR;
using MediatR.Extensions.FluentValidation.AspNetCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UsersService.Core.AppSettings;
using UsersService.Core.Helpers.CodeConfirmationHelper;
using UsersService.Core.Helpers.ResetPasswordCommandHelper;
using UsersService.Core.Helpers.UserHelper;

namespace UsersService.Core;

/// <summary>
/// Adding all Core services to DI Container
/// </summary>
public static class DependencyInjection
{
    public static Assembly CurrentAssembly => Assembly.GetExecutingAssembly();

    public static void AddCore(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAppSettings(configuration);

        services.AddMediatR(CurrentAssembly);
        services.AddFluentValidation(new []{ CurrentAssembly });
        
        services.AddHelpers();

        services.AddHttpContextAccessor();
    }

    private static void AddHelpers(this IServiceCollection services)
    {
        services.AddScoped<IUserHelper, UserHelper>();

        services.AddScoped<ICodeConfirmationHelper, CodeConfirmationHelper>();

        services.AddScoped<IResetPasswordCommandHelper, ResetPasswordCommandHelper>();
    }

    private static void AddAppSettings(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<CodeConfirmationSettings>(
            configuration.GetSection(CodeConfirmationSettings.CodeConfirmation));

        services.Configure<EmailConfirmationCodeSendingSettings>(
            configuration.GetSection(EmailConfirmationCodeSendingSettings.EmailConfirmationCodeSending));

        services.Configure<PhoneNumberConfirmationCodeSendingSettings>(configuration.GetSection(
            PhoneNumberConfirmationCodeSendingSettings
                .PhoneNumberConfirmationCodeSending));
    }
}