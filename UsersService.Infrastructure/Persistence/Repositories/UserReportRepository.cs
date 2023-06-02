using UsersService.Core.Repositories;
using UsersService.Domain.Entities;

namespace UsersService.Infrastructure.Persistence.Repositories;

public class UserReportRepository : RepositoryBase, IUserReportRepository
{
    public UserReportRepository(AppDbContext context) : base(context)
    {
    }

    public Task<bool> ExistsAsync(Guid initiatorId, Guid reportedUserId)
    {
        return Task.FromResult(true);
        // return Context.UserReports.AnyAsync(r => r.InitiatorId == initiatorId && r.ReportedUserId == reportedUserId);
    }

    public Task CreateAsync(Guid initiatorId, Guid userForReportingId, string reason)
    {
        // var report = new AppUserReport
        // {
        //     Reason = reason,
        //     InitiatorId = initiatorId,
        //     ReportedUserId = userForReportingId,
        // };

        // Context.UserReports.Add(report);

        // return Context.SaveChangesAsync();
        return Task.FromResult(1);
    }
}