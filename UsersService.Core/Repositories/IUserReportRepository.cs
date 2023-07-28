namespace UsersService.Core.Repositories;

public interface IUserReportRepository : IRepository
{
    Task<bool> ExistsAsync(Guid initiatorId, Guid reportedUserId);

    Task CreateAsync(Guid initiatorId, Guid userForReportingId, string reason, DateTime createdAt);
}