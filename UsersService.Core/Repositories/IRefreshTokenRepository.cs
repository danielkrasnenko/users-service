using UsersService.Core.RequestHandlers.Users.v1.Commands.CreateAuthTokens;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;
using UsersService.Domain.Entities;

namespace UsersService.Core.Repositories;

public interface IRefreshTokenRepository : IRepository
{
    Task<RefreshTokenResponse?> GetAsync(Guid ownerId, Guid deviceId);

    Task<RefreshTokenResponse?> GetAsync(Guid ownerId, string value);

    Task<RefreshTokenWithOwnerResponse?> GetWithOwnerAsync(string value, Guid ownerId);

    Task<bool> ExistsAsync(Guid ownerId, Guid deviceId);

    Task<RefreshTokenResponse> SaveAsync(RefreshToken refreshToken);

    Task<RefreshTokenResponse> UpdateAsync(Guid ownerId, Guid deviceId, CreateAuthTokensCommand command, UpdateRefreshTokenDto updateRefreshTokenDto);
}