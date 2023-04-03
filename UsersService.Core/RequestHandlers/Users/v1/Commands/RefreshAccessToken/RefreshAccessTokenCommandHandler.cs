using System.Security.Claims;
using MediatR;
using UsersService.Core.Exceptions.Base;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Core.Resources.Users;
using UsersService.Core.Services.AppClock;
using UsersService.Core.Services.JwtAuthService;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.RefreshAccessToken;

/// <summary>
/// Request handler for <see cref="RefreshAccessTokenCommand"/>
/// </summary>
public class RefreshAccessTokenCommandHandler : IRequestHandler<RefreshAccessTokenCommand, RefreshAccessTokenResponse>
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;

    private readonly IJwtAuthService _jwtAuthService;

    private readonly IAppClock _appClock;

    public RefreshAccessTokenCommandHandler(IRefreshTokenRepository refreshTokenRepository, IJwtAuthService jwtAuthService, IAppClock appClock)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _jwtAuthService = jwtAuthService;
        _appClock = appClock;
    }

    public async Task<RefreshAccessTokenResponse> Handle(RefreshAccessTokenCommand request, CancellationToken cancellationToken)
    {
        var userId = ExtractUserIdFromAccessToken(request.AccessToken);
        
        var refreshToken = await _refreshTokenRepository.GetWithOwnerAsync(request.RefreshTokenValue, userId);

        if (refreshToken is null || refreshToken.ExpirationDate < _appClock.CurrentTimestamp)
        {
            throw new BadRequestException(UserResources.RefreshTokenWasNotFoundOrExpired);
        }

        var (accessToken, accessTokenExpirationDate) = TryCreateAccessTokenAsync(refreshToken.Owner);

        return new RefreshAccessTokenResponse
        {
            AccessToken = accessToken,
            AccessTokenExpirationDate = accessTokenExpirationDate
        };
    }

    private Guid ExtractUserIdFromAccessToken(string accessToken)
    {
        ClaimsPrincipal claimsPrincipal;
        
        try
        {
            claimsPrincipal = _jwtAuthService.GetPrincipalFromToken(accessToken);
        }
        catch (BaseArgumentException exception)
        {
            throw new BadRequestException(exception.Message);
        }
        
        var claimUserId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);

        if (claimUserId is null || !Guid.TryParse(claimUserId, out var userId))
        {
            throw new BadRequestException(UserResources.InvalidJwtClaims);
        }

        return userId;
    }
    
    private (string token, DateTime expirationDate) TryCreateAccessTokenAsync(UserDto user)
    {
        try
        {
            return _jwtAuthService.GenerateAccessToken(user);
        }
        catch (BaseArgumentException exception)
        {
            throw new BadRequestException(exception.Message);
        }
    }
}