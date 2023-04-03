using System.Text.Json.Serialization;
using UsersService.Core.Services.FacebookAuthService;

namespace UsersService.Infrastructure.Services.FacebookAuthService;

/// <summary>
/// User information from Facebook
/// </summary>
public class FacebookUserInfo : IFacebookUserInfo
{
    public string Id { get; set; } = string.Empty;
    
    [JsonPropertyName("first_name")]
    public string FirstName { get; set; } = string.Empty;
    
    [JsonPropertyName("last_name")]
    public string LastName { get; set; } = string.Empty;
    
    public string Email { get; set; } = string.Empty;
    
    [JsonIgnore]
    public string Name
    {
        get => $"{FirstName} {LastName}";
        set { }
    }
}