using Microsoft.Extensions.DependencyInjection;
using UsersService.Core.Repositories;
using UsersService.Infrastructure.Persistence.Repositories;

namespace UsersService.Infrastructure.Persistence;

public static class RepositoriesDependencyInjection
{
    public static void AddInfrastructureRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
    }
}