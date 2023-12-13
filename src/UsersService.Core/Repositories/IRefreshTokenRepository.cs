using UsersService.Core.Common.Dtos;
using UsersService.Core.RequestHandlers.Users.v1.Commands.CreateAuthTokens;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;

namespace UsersService.Core.Repositories;

public interface IRefreshTokenRepository : IRepository
{
    Task<RefreshTokenResponse?> GetAsync(Guid userId, Guid deviceId);

    Task<RefreshTokenResponse?> GetAsync(Guid userId, string value);

    Task<RefreshTokenData?> GetDataAsync(string value, Guid userId);

    Task<bool> ExistsAsync(Guid userId, Guid deviceId);

    Task<RefreshTokenResponse> CreateAsync(CreateRefreshTokenDto refreshTokenDto);

    Task UpdateAsync(Guid tokenId, UpdateRefreshTokenDto updateRefreshTokenDto);

    Task<RefreshTokenResponse> UpdateAsync(Guid userId, Guid deviceId, CreateAuthTokensCommand command,
        UpdateRefreshTokenDto updateRefreshTokenDto);
}