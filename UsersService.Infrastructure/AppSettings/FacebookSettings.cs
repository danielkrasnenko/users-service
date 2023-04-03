namespace UsersService.Infrastructure.AppSettings;

public class FacebookSettings
{
    public const string Facebook = "Facebook";
    
    public string AppId { get; set; } = string.Empty;

    public string AppSecret { get; set; } = string.Empty;

    public string RedirectUri { get; set; } = string.Empty;
}