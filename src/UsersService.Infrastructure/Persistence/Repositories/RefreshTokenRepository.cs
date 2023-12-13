using Microsoft.EntityFrameworkCore;
using UsersService.Core.Common.Dtos;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Commands.CreateAuthTokens;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;
using UsersService.Domain.Entities;

namespace UsersService.Infrastructure.Persistence.Repositories;

public class RefreshTokenRepository : RepositoryBase, IRefreshTokenRepository
{
    public RefreshTokenRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<RefreshTokenResponse?> GetAsync(Guid userId, Guid deviceId)
    {
        return await Context.RefreshTokens
            .Where(rt => rt.UserId == userId && rt.DeviceId == deviceId)
            .Select(rt => new RefreshTokenResponse
            {
                Value = rt.Value,
                DeviceId = rt.DeviceId,
                ExpirationDate = rt.ExpirationDate,
                LastModifiedAt = rt.LastModifiedAt,
                UserId = rt.UserId
            })
            .FirstOrDefaultAsync();
    }

    public async Task<RefreshTokenResponse?> GetAsync(Guid userId, string value)
    {
        return await Context.RefreshTokens
            .Where(rt => rt.Value == value && rt.UserId == userId)
            .Select(rt => new RefreshTokenResponse
            {
                Value = rt.Value,
                DeviceId = rt.DeviceId,
                ExpirationDate = rt.ExpirationDate,
                LastModifiedAt = rt.LastModifiedAt,
                UserId = rt.UserId
            })
            .FirstOrDefaultAsync();
    }

    public Task<RefreshTokenData?> GetDataAsync(string value, Guid userId)
    {
        return Context.RefreshTokens
            .Where(rt => rt.Value == value && rt.UserId == userId)
            .Include(rt => rt.User)
            .Select(rt => new RefreshTokenData
            {
                Id = rt.Id,
                Value = rt.Value,
                DeviceId = rt.DeviceId,
                ExpirationDate = rt.ExpirationDate,
                CreatedAt = rt.CreatedAt,
                LastModifiedAt = rt.LastModifiedAt,
                UserId = rt.UserId,
                UserRoles = rt.User.UserRoles.Select(r => r.Role.Name).ToList()
            })
            .FirstOrDefaultAsync();
    }

    public Task<bool> ExistsAsync(Guid userId, Guid deviceId)
    {
        return Context.RefreshTokens
            .Where(rt => rt.UserId == userId && rt.DeviceId == deviceId)
            .Select(rt => new RefreshTokenResponse
            {
                Value = rt.Value,
                DeviceId = rt.DeviceId,
                ExpirationDate = rt.ExpirationDate,
                LastModifiedAt = rt.LastModifiedAt,
                UserId = rt.UserId
            })
            .AnyAsync();
    }

    public async Task<RefreshTokenResponse> CreateAsync(CreateRefreshTokenDto refreshTokenDto)
    {
        var refreshToken = new RefreshToken
        {
            Value = refreshTokenDto.Value,
            ExpirationDate = refreshTokenDto.ExpirationDate,
            UserId = refreshTokenDto.UserId,
            DeviceId = refreshTokenDto.DeviceId,
            DeviceName = refreshTokenDto.DeviceName,
            IpAddress = refreshTokenDto.IpAddress,
            CreatedAt = refreshTokenDto.CreatedAt,
            LastModifiedAt = refreshTokenDto.LastModifiedAt
        };

        Context.Add(refreshToken);
        await Context.SaveChangesAsync(CancellationToken.None);

        return new RefreshTokenResponse
        {
            Value = refreshToken.Value,
            DeviceId = refreshToken.DeviceId,
            ExpirationDate = refreshToken.ExpirationDate,
            LastModifiedAt = refreshToken.LastModifiedAt,
            UserId = refreshToken.UserId
        };
    }

    public Task UpdateAsync(Guid tokenId, UpdateRefreshTokenDto updateRefreshTokenDto)
    {
        return Context.RefreshTokens
            .Where(rt => rt.Id == tokenId)
            .ExecuteUpdateAsync(calls => calls
                .SetProperty(rt => rt.Value, updateRefreshTokenDto.Value)
                .SetProperty(rt => rt.ExpirationDate, updateRefreshTokenDto.ExpirationDate)
                .SetProperty(rt => rt.LastModifiedAt, updateRefreshTokenDto.LastModifiedAt)
            );
    }

    public async Task<RefreshTokenResponse> UpdateAsync(Guid userId, Guid deviceId, CreateAuthTokensCommand command,
        UpdateRefreshTokenDto updateRefreshTokenDto)
    {
        await Context.RefreshTokens
            .Where(rt => rt.UserId == userId && rt.DeviceId == deviceId)
            .ExecuteUpdateAsync(calls => calls
                .SetProperty(rt => rt.Value, updateRefreshTokenDto.Value)
                .SetProperty(rt => rt.ExpirationDate, updateRefreshTokenDto.ExpirationDate)
                .SetProperty(rt => rt.LastModifiedAt, updateRefreshTokenDto.LastModifiedAt)
                .SetProperty(rt => rt.IpAddress, command.IpAddress)
            );

        return new RefreshTokenResponse
        {
            DeviceId = deviceId,
            UserId = userId,
            Value = updateRefreshTokenDto.Value,
            ExpirationDate = updateRefreshTokenDto.ExpirationDate,
            LastModifiedAt = updateRefreshTokenDto.LastModifiedAt
        };
    }
}