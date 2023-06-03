using Microsoft.Extensions.DependencyInjection;
using UsersService.Core.Repositories;
using UsersService.Infrastructure.Persistence.Repositories;

namespace UsersService.Infrastructure.Persistence;

public static class RepositoriesDependencyInjection
{
    public static void AddInfrastructureRepositories(this IServiceCollection services)
    {
        services.AddScoped<IRepository, RepositoryBase>();

        services.AddScoped<IUserRepository, UserRepository>();
        
        services.AddScoped<IUserBlockRepository, UserBlockRepository>();

        services.AddScoped<IUserReportRepository, UserReportRepository>();

        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

        services.AddScoped<IPhoneNumberConfirmationRepository, PhoneNumberConfirmationRepository>();

        services.AddScoped<IEmailConfirmationRepository, EmailConfirmationRepository>();

        services.AddScoped<IPasswordResetByPhoneNumberConfirmationRepository,
            PasswordResetByPhoneNumberConfirmationRepository>();

        services.AddScoped<IPasswordResetByEmailConfirmationRepository,
            PasswordResetByEmailConfirmationRepository>();
    }
}