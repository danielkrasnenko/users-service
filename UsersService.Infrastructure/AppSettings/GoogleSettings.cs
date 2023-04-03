namespace UsersService.Infrastructure.AppSettings;

public class GoogleSettings
{
    public const string Google = "Google";
    
    public string ClientId { get; set; } = string.Empty;

    public string ClientSecret { get; set; } = string.Empty;

    public string RedirectUri { get; set; } = string.Empty;
}