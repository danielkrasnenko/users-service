namespace UsersService.Infrastructure.AppSettings;

public class AppleSettings
{
    public const string Apple = "Apple";
    
    public string ClientId { get; set; } = string.Empty;

    public string ClientSecret { get; set; } = string.Empty;

    public string RedirectUri { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    public string Issuer { get; set; } = string.Empty;

    public int IssuedAt { get; set; }

    public int Expires { get; set; }
}