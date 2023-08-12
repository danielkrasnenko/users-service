namespace UsersService.Infrastructure.AppSettings;

public class RabbitMqSettings
{
    public const string RabbitMq = "RabbitMq";

    public string Uri { get; init; } = null!;

    /// <summary>
    /// Will be injected from User Secrets
    /// </summary>
    public string Username { get; init; } = null!;

    /// <summary>
    /// Will be injected from User Secrets
    /// </summary>
    public string Password { get; init; } = null!;
}