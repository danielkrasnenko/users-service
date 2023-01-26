using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using UsersService.Domain.Entities;
using UsersService.Infrastructure.AppOptions;
using UsersService.Infrastructure.Persistence;
using UsersService.Infrastructure.Services;

namespace UsersService.Infrastructure;

/// <summary>
/// Infrastructure services for DI container
/// </summary>
public static class DependencyInjection
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAppSettings(configuration);

        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(BuildDbConnectionString(configuration),
            builder =>
            {
                builder.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
                builder.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery);
            }));
        
        services.AddAspIdentity();
        
        services.AddInfrastructureRepositories();
        
        services.AddInfrastructureServices();
    }
    
    private static void AddAspIdentity(this IServiceCollection services)
    {
        services
            .AddIdentity<AppUser, IdentityRole<Guid>>(options => options.User.RequireUniqueEmail = true)
            .AddEntityFrameworkStores<AppDbContext>()
            .AddUserStore<UserStore<AppUser, IdentityRole<Guid>, AppDbContext, Guid>>()
            .AddRoleStore<RoleStore<IdentityRole<Guid>, AppDbContext, Guid>>()
            .AddDefaultTokenProviders();
    }

    private static string BuildDbConnectionString(IConfiguration configuration)
    {
        var postgresStringBuilder = new NpgsqlConnectionStringBuilder(configuration.GetConnectionString(DatabaseSettings.DefaultConnection))
        {
            Password = configuration[UserSecrets.UserSecrets.DatabasePassword]
        };

        return postgresStringBuilder.ConnectionString;
    }
}