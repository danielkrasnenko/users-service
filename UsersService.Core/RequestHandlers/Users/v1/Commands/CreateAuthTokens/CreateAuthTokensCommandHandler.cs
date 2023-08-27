using MediatR;
using SharedKernel.Exceptions.Base;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;
using UsersService.Core.Utils.JwtAuthService;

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
        var userRoles = await _userRepository.GetRolesAsync(request.UserId);
        var (accessToken, accessTokenExpirationDate) = TryCreateAccessToken(request.UserId, userRoles);

        var refreshToken = await GetRefreshTokenAsync(request.UserId, request);

        return new AuthenticationDataResponse
        {
            AccessToken = accessToken,
            AccessTokenExpirationDate = accessTokenExpirationDate,
            RefreshTokenValue = refreshToken.Value,
            RefreshTokenExpirationDate = refreshToken.ExpirationDate,
            DeviceId = refreshToken.DeviceId,
            ExternalAuthServiceError = request.ExternalAuthServiceError
        };
    }

    private (string token, DateTime expirationDate) TryCreateAccessToken(Guid userId, List<string> userRoles)
    {
        try
        {
            return _jwtAuthService.GenerateAccessToken(userId, userRoles);
        }
        catch (BaseArgumentException exception)
        {
            throw new BadRequestException(exception.Message);
        }
    }
    
    private async Task<RefreshTokenResponse> GetRefreshTokenAsync(Guid userId, CreateAuthTokensCommand command)
    {
        if (command.DeviceId is null)
        {
            return await CreateRefreshTokenAsync(userId, command);
        }

        var refreshTokenExists = await _refreshTokenRepository.ExistsAsync(userId, command.DeviceId.Value);

        if (!refreshTokenExists)
        {
            return await CreateRefreshTokenAsync(userId, command);
        }

        var refreshTokenData = _jwtAuthService.GenerateDataForRefreshTokenUpdate();
        return (await _refreshTokenRepository.UpdateAsync(userId, command.DeviceId.Value, command, refreshTokenData))!;
    }

    private async Task<RefreshTokenResponse> CreateRefreshTokenAsync(Guid userId, CreateAuthTokensCommand command)
    {
        var newRefreshToken = _jwtAuthService.GenerateRefreshToken(userId, Guid.NewGuid(), command.DeviceName,
            command.LocationName, command.IpAddress);

        return await _refreshTokenRepository.CreateAsync(newRefreshToken);
    }
}