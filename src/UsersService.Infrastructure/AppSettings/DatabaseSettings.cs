namespace UsersService.Infrastructure.AppSettings;

/// <summary>
/// Database settings from appsettings
/// </summary>
public class DatabaseSettings
{
    public const string Databases = "Databases";

    public string DefaultDatabaseConnection { get; init; } = null!;

    public string DefaultDatabasePassword { get; init; } = null!;
}