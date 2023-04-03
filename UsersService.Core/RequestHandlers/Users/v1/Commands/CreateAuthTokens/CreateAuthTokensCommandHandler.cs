using MediatR;
using UsersService.Core.Exceptions.Base;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;
using UsersService.Core.Services.JwtAuthService;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.CreateAuthTokens;

public class CreateAuthTokensCommandHandler : IRequestHandler<CreateAuthTokensCommand, AuthenticationDataResponse>
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;

    private readonly IUserRepository _userRepository;

    private readonly IJwtAuthService _jwtAuthService;

    public CreateAuthTokensCommandHandler(IRefreshTokenRepository refreshTokenRepository,
        IUserRepository userRepository, IJwtAuthService jwtAuthService)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _userRepository = userRepository;
        _jwtAuthService = jwtAuthService;
    }

    public async Task<AuthenticationDataResponse> Handle(CreateAuthTokensCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetAsync(request.UserId);
        var (accessToken, accessTokenExpirationDate) = TryCreateAccessToken(user);
        var refreshToken = await GetRefreshTokenAsync(user.Id, request.DeviceId);

        return new AuthenticationDataResponse
        {
            User = user,
            AccessToken = accessToken,
            AccessTokenExpirationDate = accessTokenExpirationDate,
            RefreshTokenValue = refreshToken.Value,
            RefreshTokenExpirationDate = refreshToken.ExpirationDate,
            DeviceId = refreshToken.DeviceId,
            ExternalAuthServiceError = request.ExternalAuthServiceError
        };
    }

    private (string token, DateTime expirationDate) TryCreateAccessToken(UserDto user)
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
    
    private async Task<RefreshTokenResponse> GetRefreshTokenAsync(Guid userId, Guid? deviceId)
    {
        if (deviceId is null)
        {
            return await CreateRefreshTokenAsync(userId);
        }

        var refreshTokenExists = await _refreshTokenRepository.ExistsAsync(userId, deviceId.Value);

        if (!refreshTokenExists)
        {
            return await CreateRefreshTokenAsync(userId);
        }
        
        var dto = _jwtAuthService.GenerateDataForRefreshTokenUpdate();
        return (await _refreshTokenRepository.UpdateAsync(userId, deviceId.Value, dto))!;
    }

    private async Task<RefreshTokenResponse> CreateRefreshTokenAsync(Guid userId)
    {
        var newRefreshToken = _jwtAuthService.GenerateRefreshToken(userId, Guid.NewGuid());
        
        return await _refreshTokenRepository.SaveAsync(newRefreshToken);
    }
}