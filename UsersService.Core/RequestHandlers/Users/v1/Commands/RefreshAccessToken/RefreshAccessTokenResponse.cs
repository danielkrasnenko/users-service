namespace UsersService.Core.RequestHandlers.Users.v1.Commands.RefreshAccessToken;

public class RefreshAccessTokenResponse
{
    public string AccessToken { get; set; } = string.Empty;
    
    public DateTime AccessTokenExpirationDate { get; set; }
}