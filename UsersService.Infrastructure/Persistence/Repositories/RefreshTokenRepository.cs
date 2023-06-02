using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Commands.CreateAuthTokens;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;
using UsersService.Domain.Entities;

namespace UsersService.Infrastructure.Persistence.Repositories;

public class RefreshTokenRepository : RepositoryBase, IRefreshTokenRepository
{
    private readonly IMapper _mapper;
    
    public RefreshTokenRepository(AppDbContext context, IMapper mapper) : base(context)
    {
        _mapper = mapper;
    }

    public async Task<RefreshTokenResponse?> GetAsync(Guid ownerId, Guid deviceId)
    {
        return await Context.RefreshTokens
            .Where(rt => rt.OwnerId == ownerId && rt.DeviceId == deviceId)
            .ProjectTo<RefreshTokenResponse>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task<RefreshTokenResponse?> GetAsync(Guid ownerId, string value)
    {
        return await Context.RefreshTokens
            .Where(rt => rt.Value == value && rt.OwnerId == ownerId)
            .ProjectTo<RefreshTokenResponse>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public Task<RefreshTokenWithOwnerResponse?> GetWithOwnerAsync(string value, Guid ownerId)
    {
        return Context.RefreshTokens
            .Where(rt => rt.Value == value && rt.OwnerId == ownerId)
            .Include(rt => rt.Owner)
            .ProjectTo<RefreshTokenWithOwnerResponse>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public Task<bool> ExistsAsync(Guid ownerId, Guid deviceId)
    {
        return Context.RefreshTokens
            .Where(rt => rt.OwnerId == ownerId && rt.DeviceId == deviceId)
            .ProjectTo<RefreshTokenResponse>(_mapper.ConfigurationProvider)
            .AnyAsync();
    }

    public async Task<RefreshTokenResponse> SaveAsync(RefreshToken refreshToken)
    {
        Context.Add(refreshToken);
        await Context.SaveChangesAsync(CancellationToken.None);

        return _mapper.Map<RefreshTokenResponse>(refreshToken);
    }

    public async Task<RefreshTokenResponse> UpdateAsync(Guid ownerId, Guid deviceId, CreateAuthTokensCommand command,
        UpdateRefreshTokenDto updateRefreshTokenDto)
    {
        var refreshToken = await Context.RefreshTokens.FirstAsync(rt =>
            rt.OwnerId == ownerId && rt.DeviceId == deviceId);

        refreshToken.Value = updateRefreshTokenDto.Value;
        refreshToken.ExpirationDate = updateRefreshTokenDto.ExpirationDate;
        refreshToken.LastModifiedAt = updateRefreshTokenDto.LastModifiedAt;
        refreshToken.LocationName = command.LocationName;
        refreshToken.IpAddress = command.IpAddress;

        await Context.SaveChangesAsync(CancellationToken.None);

        return _mapper.Map<RefreshTokenResponse>(refreshToken);
    }
}