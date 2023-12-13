using System.Security.Claims;
using MediatR;
using SharedKernel.Exceptions.Web;
using SharedKernel.Services.AppClock;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;
using UsersService.Core.Resources.Users;
using UsersService.Core.Utils.JwtAuthService;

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

        var refreshTokenData = await _refreshTokenRepository.GetDataAsync(request.RefreshTokenValue, userId);

        if (refreshTokenData is null)
        {
            throw new BadRequestException(UserResources.RefreshTokenWasNotFound);
        }

        if (refreshTokenData.ExpirationDate < _appClock.CurrentTimestamp)
        {
            throw new BadRequestException(UserResources.RefreshTokenIsExpired);
        }

        var (accessToken, accessTokenExpirationDate) = TryCreateAccessTokenAsync(refreshTokenData);

        var response = new RefreshAccessTokenResponse
        {
            AccessToken = accessToken,
            AccessTokenExpirationDate = accessTokenExpirationDate,
            RefreshTokenValue = refreshTokenData.Value,
            RefreshTokenExpirationDate = refreshTokenData.ExpirationDate
        };

        if (!_jwtAuthService.TryUpdateRefreshToken(refreshTokenData, out var updateRefreshTokenDto) || updateRefreshTokenDto is null)
        {
            return response;
        }

        await _refreshTokenRepository.UpdateAsync(refreshTokenData.Id, updateRefreshTokenDto);

        response.RefreshTokenValue = updateRefreshTokenDto.Value;
        response.RefreshTokenExpirationDate = updateRefreshTokenDto.ExpirationDate;

        return response;
    }

    private Guid ExtractUserIdFromAccessToken(string accessToken)
    {
        var claimsPrincipal = _jwtAuthService.GetPrincipalFromToken(accessToken);

        var claimUserId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);

        if (claimUserId is null || !Guid.TryParse(claimUserId, out var userId))
        {
            throw new BadRequestException(UserResources.InvalidJwtClaims);
        }

        return userId;
    }

    private (string token, DateTime expirationDate) TryCreateAccessTokenAsync(RefreshTokenData refreshTokenData)
    {
        try
        {
            return _jwtAuthService.GenerateAccessToken(refreshTokenData.UserId, refreshTokenData.UserRoles,
                refreshTokenData.DeviceId);
        }
        catch (Exception)
        {
            throw new BadRequestException(UserResources.CouldCreateJwt);
        }
    }
}