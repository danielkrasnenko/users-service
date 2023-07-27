using UsersService.Core.RequestHandlers.Users.v1.Commands.CreateAuthTokens;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;
using UsersService.Domain.Entities;

namespace UsersService.Core.Repositories;

public interface IRefreshTokenRepository : IRepository
{
    Task<RefreshTokenResponse?> GetAsync(Guid userId, Guid deviceId);

    Task<RefreshTokenResponse?> GetAsync(Guid userId, string value);

    Task<RefreshTokenWithUserResponse?> GetWithOwnerAsync(string value, Guid userId);

    Task<bool> ExistsAsync(Guid userId, Guid deviceId);

    Task<RefreshTokenResponse> SaveAsync(RefreshToken refreshToken);

    Task<RefreshTokenResponse> UpdateAsync(Guid userId, Guid deviceId, CreateAuthTokensCommand command,
        UpdateRefreshTokenDto updateRefreshTokenDto);
}