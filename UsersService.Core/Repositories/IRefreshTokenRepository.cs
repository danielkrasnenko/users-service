using UsersService.Core.RequestHandlers.Users.Common.Dtos;
using UsersService.Domain.Entities;

namespace UsersService.Core.Repositories;

public interface IRefreshTokenRepository : IRepository
{
    Task<ReadRefreshTokenDto?> GetAsync(Guid ownerId, Guid deviceId, CancellationToken cancellationToken);

    Task<ReadRefreshTokenWithOwnerDto?> GetWithOwner(string value, Guid ownerId, CancellationToken cancellationToken);

    Task<bool> ExistsAsync(Guid ownerId, Guid deviceId, CancellationToken cancellationToken);

    Task<ReadRefreshTokenDto> SaveAsync(RefreshToken refreshToken);

    Task<ReadRefreshTokenDto?> UpdateAsync(Guid ownerId, Guid deviceId, UpdateRefreshTokenDto updateRefreshTokenDto, CancellationToken cancellationToken);
}