using Microsoft.EntityFrameworkCore;
using UsersService.Core.Repositories;
using UsersService.Domain.Entities;
using Z.EntityFramework.Plus;

namespace UsersService.Infrastructure.Persistence.Repositories;

public class UserBlockRepository : RepositoryBase, IUserBlockRepository
{
    public UserBlockRepository(AppDbContext context) : base(context)
    {
    }

    public Task<bool> ExistsAsync(Guid initiatorId, Guid blockedUserId)
    {
        return Context.UserBlocks.AnyAsync(b => b.InitiatorId == initiatorId && b.BlockedUserId == blockedUserId);
    }

    public async Task CreateAsync(Guid initiatorId, Guid blockedUserId)
    {
        var block = new AppUserBlock { InitiatorId = initiatorId, BlockedUserId = blockedUserId };

        Context.UserBlocks.Add(block);

        await Context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(Guid initiatorId, Guid blockedUserId)
    {
        return await Context.UserBlocks
            .Where(b => b.InitiatorId == initiatorId && b.BlockedUserId == blockedUserId)
            .DeleteAsync() > 0;
    }
}