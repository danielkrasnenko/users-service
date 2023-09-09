using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace UsersService.Infrastructure.Persistence;

public static class AppDbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        try
        {
            var context = scope.ServiceProvider.GetService<AppDbContext>();

            if (context is not null && context.Database.IsNpgsql())
            {
                await SyncDatabaseAsync(context);
            }
        }
        catch (Exception exception)
        {
            var logger = scope.ServiceProvider.GetService<ILogger>();
            logger?.LogError(exception, "An error occurred while seeding the database");
        }
    }

    private static async Task SyncDatabaseAsync(AppDbContext context)
    {
        await context.Database.MigrateAsync();

        await using var connection = (NpgsqlConnection)context.Database.GetDbConnection();

        await connection.OpenAsync();
        await connection.ReloadTypesAsync();
    }
}