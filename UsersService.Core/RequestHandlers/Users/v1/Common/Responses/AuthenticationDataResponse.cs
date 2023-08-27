namespace UsersService.Core.RequestHandlers.Users.v1.Common.Responses;

public class AuthenticationDataResponse
{
    public string AccessToken { get; set; } = null!;

    public DateTime AccessTokenExpirationDate { get; set; }

    public string RefreshTokenValue { get; set; } = null!;

    public DateTime RefreshTokenExpirationDate { get; set; }

    public Guid DeviceId { get; set; }

    public string? ExternalAuthServiceError { get; set; }
}