using MassTransit;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Npgsql.TypeMapping;
using SharedKernel.AppSettings;
using SharedKernel.Enums;
using SharedKernel.Exceptions.Base;
using SharedKernel.Services.BasicJwtAuthService.AppSettings;
using UsersService.Domain.Entities;
using UsersService.Domain.Enums;
using UsersService.Infrastructure.AppSettings;
using UsersService.Infrastructure.Persistence;
using UsersService.Infrastructure.Utils;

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

        var dataSource = dataSourceBuilder.Build();

        services.AddDbContext<AppDbContext>(opt =>
                opt.UseNpgsql(dataSource,
                        builder =>
                        {
                            builder.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
                            builder.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery);
                        })
                    .UseSnakeCaseNamingConvention()
            )
            .AddHealthChecks()
            .AddDbContextCheck<AppDbContext>();

        services.AddMassTransit(busCfg =>
        {
            busCfg.SetEndpointNameFormatter(new SnakeCaseEndpointNameFormatter("users_service__", false));

            busCfg.AddEntityFrameworkOutbox<AppDbContext>(cfg =>
            {
                cfg.UsePostgres();

                cfg.UseBusOutbox();

                cfg.DuplicateDetectionWindow = TimeSpan.FromMinutes(30);
            });

            busCfg.UsingRabbitMq((context, cfg) =>
            {
                var rabbitMqSettings = configuration.GetSection(RabbitMqSettings.RabbitMq).Get<RabbitMqSettings>();

                cfg.Host(new Uri(rabbitMqSettings!.Uri), h =>
                {
                    h.Username(rabbitMqSettings.Username);
                    h.Password(rabbitMqSettings.Password);
                });

                cfg.SetQuorumQueue();

                cfg.PrefetchCount = 32;
                cfg.Durable = true;
                cfg.AutoDelete = false;

                cfg.ReceiveEndpoint(c =>
                {
                    c.DiscardSkippedMessages();
                });

                cfg.ConfigureEndpoints(context);
            });
        });

        services.AddAspIdentity();

        services.AddInfrastructureRepositories();

        services.AddInfrastructureServices();
    }

    private static void AddAppSettings(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtAuthSettings>(configuration.GetSection(BasicJwtAuthSettings.JwtAuth));

        services.Configure<DatabaseSettings>(configuration.GetSection(DatabaseSettings.Databases));

        services.Configure<RabbitMqSettings>(configuration.GetSection(RabbitMqSettings.RabbitMq));

        services.Configure<GoogleSettings>(configuration.GetSection(GoogleSettings.Google));

        services.Configure<AppleSettings>(configuration.GetSection(AppleSettings.Apple));

        services.Configure<FacebookSettings>(configuration.GetSection(FacebookSettings.Facebook));

        services.Configure<DeploymentSettings>(configuration.GetSection(DeploymentSettings.SectionName));
    }

    private static string BuildDbConnectionString(IConfiguration configuration)
    {
        var databaseSettings = configuration.GetSection(DatabaseSettings.Databases).Get<DatabaseSettings>() ??
                               throw new InvalidApplicationStateException("No databases settings provided");

        var postgresStringBuilder = new NpgsqlConnectionStringBuilder(databaseSettings.DefaultDatabaseConnection)
            .TryLoadPasswordIfNotSpecified(databaseSettings);

        return postgresStringBuilder.ConnectionString;
    }

    private static NpgsqlConnectionStringBuilder TryLoadPasswordIfNotSpecified(this NpgsqlConnectionStringBuilder builder, DatabaseSettings databaseSettings)
    {
        if (!string.IsNullOrWhiteSpace(builder.Password))
        {
            return builder;
        }

        if (string.IsNullOrWhiteSpace(databaseSettings.DefaultDatabasePassword))
        {
            throw new ApplicationException("Database password was not provided");
        }

        builder.Password = databaseSettings.DefaultDatabasePassword;

        return builder;
    }

    private static void MapEnums(this INpgsqlTypeMapper dataSourceBuilder)
    {
        dataSourceBuilder.MapEnum<UserStatus>();
        dataSourceBuilder.MapEnum<AppLanguage>();
        dataSourceBuilder.MapEnum<ExternalAuthService>();
    }

    private static void AddAspIdentity(this IServiceCollection services)
    {
        services
            .AddIdentity<User, AppRole>(opt => opt.User.AllowedUserNameCharacters = string.Empty)
            .AddRoles<AppRole>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddUserStore<UserStore<User, AppRole, AppDbContext, Guid, IdentityUserClaim<Guid>, UserAppRole, UserLogin, IdentityUserToken<Guid>, IdentityRoleClaim<Guid>>>()
            .AddRoleStore<RoleStore<AppRole, AppDbContext, Guid, UserAppRole, IdentityRoleClaim<Guid>>>()
            .AddDefaultTokenProviders();
    }
}