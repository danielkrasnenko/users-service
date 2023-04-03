using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;

namespace UsersService.Core.RequestHandlers.Users.v1.Common.Responses;

public class AuthenticationDataResponse
{
    public UserDto User { get; set; } = null!;
    
    public string AccessToken { get; set; } = string.Empty;
    
    public DateTime AccessTokenExpirationDate { get; set; }
 
    public string RefreshTokenValue { get; set; } = string.Empty;
    
    public DateTime RefreshTokenExpirationDate { get; set; }

    public Guid DeviceId { get; set; }

    public string? ExternalAuthServiceError { get; set; }
}