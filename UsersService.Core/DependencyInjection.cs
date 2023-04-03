using System.Reflection;
using AutoMapper;
using MediatR;
using MediatR.Extensions.FluentValidation.AspNetCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UsersService.Core.Helpers.CodeConfirmationHelper;
using UsersService.Core.Helpers.ResetPasswordCommandHelper;
using UsersService.Core.Helpers.UserHelper;
using UsersService.Core.Mappings;

namespace UsersService.Core;

/// <summary>
/// Adding all Core services to DI Container
/// </summary>
public static class DependencyInjection
{
    public static void AddCore(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(GenerateMapper());

        var currentAssembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(currentAssembly);
        services.AddFluentValidation(new []{ currentAssembly });
        
        services.AddHelpers();

        services.AddHttpContextAccessor();
    }

    private static IMapper GenerateMapper()
    {
        var mapperConfiguration = new MapperConfiguration(mc => mc.AddProfile(new MappingProfile()));
        mapperConfiguration.AssertConfigurationIsValid();

        return mapperConfiguration.CreateMapper();
    }
    
    private static void AddHelpers(this IServiceCollection services)
    {
        services.AddScoped<IUserHelper, UserHelper>();

        services.AddScoped<ICodeConfirmationHelper, CodeConfirmationHelper>();

        services.AddScoped<IResetPasswordCommandHelper, ResetPasswordCommandHelper>();
    }
}