namespace UsersService.Infrastructure.AppSettings;

public class RabbitMqSettings
{
    public const string RabbitMq = "RabbitMQ";

    public string HostName { get; set; } = string.Empty;

    public int Port { get; set; }
}