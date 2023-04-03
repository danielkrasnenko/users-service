using MediatR;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.RefreshAccessToken;

public class RefreshAccessTokenCommand : IRequest<RefreshAccessTokenResponse>
{
    public string AccessToken { get; set; } = string.Empty;
    
    public string RefreshTokenValue { get; set; } = string.Empty;
}