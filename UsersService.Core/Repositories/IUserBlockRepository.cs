namespace UsersService.Core.Repositories;

public interface IUserBlockRepository : IRepository
{
    Task<bool> ExistsAsync(Guid initiatorId, Guid blockedUserId);

    Task CreateAsync(Guid initiatorId, Guid blockedUserId, DateTime blockedAt);

    Task<bool> DeleteAsync(Guid initiatorId, Guid blockedUserId);
}