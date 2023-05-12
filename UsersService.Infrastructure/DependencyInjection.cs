using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using Npgsql.TypeMapping;
using SharedKernel.AppSettings;
using SharedKernel.Enums;
using UsersService.Core.Helpers;
using UsersService.Domain.Entities;
using UsersService.Domain.Enums;
using UsersService.Infrastructure.AppSettings;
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

        var dataSourceBuilder = new NpgsqlDataSourceBuilder(BuildDbConnectionString(configuration));
        dataSourceBuilder.MapEnums();

        services.AddDbContext<AppDbContext>(opt =>
            opt.UseNpgsql(dataSourceBuilder.Build(),
                builder =>
                {
                    builder.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
                    builder.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery);
                })
                .UseSnakeCaseNamingConvention()
        );

        services.AddAspIdentity();

        services.AddInfrastructureRepositories();

        services.AddInfrastructureServices();
    }

    private static void AddAppSettings(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions();

        services.Configure<JwtAuthSettings>(configuration.GetSection(JwtAuthSettings.JwtAuth));

        services.Configure<RabbitMqSettings>(configuration.GetSection(RabbitMqSettings.RabbitMq));

        services.Configure<CodeConfirmationSettings>(
            configuration.GetSection(CodeConfirmationSettings.CodeConfirmation));

        services.Configure<GoogleSettings>(configuration.GetSection(GoogleSettings.Google));

        services.Configure<AppleSettings>(configuration.GetSection(AppleSettings.Apple));

        services.Configure<FacebookSettings>(configuration.GetSection(FacebookSettings.Facebook));
    }

    private static void MapEnums(this INpgsqlTypeMapper dataSourceBuilder)
    {
        dataSourceBuilder.MapEnum<AppUserStatus>();
        dataSourceBuilder.MapEnum<Language>();
        dataSourceBuilder.MapEnum<ExternalAuthService>();
    }

    private static void AddAspIdentity(this IServiceCollection services)
    {
        // Disable UserName validation by assigning empty string to AllowedUserNameCharacters opt.
        // see dotnetcore, src\Identity\Extensions.Core\src\UserValidator.cs:52
        services
            .AddIdentity<AppUser, AppRole>(opt => opt.User.AllowedUserNameCharacters = string.Empty)
            .AddRoles<AppRole>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddUserStore<UserStore<AppUser, AppRole, AppDbContext, Guid>>()
            .AddRoleStore<RoleStore<AppRole, AppDbContext, Guid>>()
            .AddDefaultTokenProviders();
    }

    private static string BuildDbConnectionString(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(DatabaseSettings.DefaultConnection);
        var postgresStringBuilder = new NpgsqlConnectionStringBuilder(connectionString).HydrateDbConnectionStringPasswordIfNotSet(configuration);
        return postgresStringBuilder.ConnectionString;
    }

    private static NpgsqlConnectionStringBuilder HydrateDbConnectionStringPasswordIfNotSet(this NpgsqlConnectionStringBuilder builder, IConfiguration configuration)
    {
        var passwordFromSecrets = configuration[UserSecrets.UserSecrets.DatabasePassword];
        if (builder.Password.IsNullOrEmpty() && !passwordFromSecrets.IsNullOrEmpty())
        {
            builder.Password = passwordFromSecrets;
        };
        return builder;
    }
}