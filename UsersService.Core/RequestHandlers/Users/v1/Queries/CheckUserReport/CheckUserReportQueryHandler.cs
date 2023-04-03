using MediatR;
using UsersService.Core.Repositories;
using UsersService.Core.Services.UserAccessor;

namespace UsersService.Core.RequestHandlers.Users.v1.Queries.CheckUserReport;

public class CheckUserReportQueryHandler : IRequestHandler<CheckUserReportQuery, CheckUserReportResponse>
{
    private readonly IUserReportRepository _userReportRepository;

    private readonly IUserAccessor _userAccessor;

    public CheckUserReportQueryHandler(IUserReportRepository userReportRepository, IUserAccessor userAccessor)
    {
        _userReportRepository = userReportRepository;
        _userAccessor = userAccessor;
    }

    public async Task<CheckUserReportResponse> Handle(CheckUserReportQuery request, CancellationToken cancellationToken)
    {
        return new CheckUserReportResponse
        {
            Exists = await _userReportRepository.ExistsAsync(_userAccessor.UserId, request.ReportedUserId)
        };
    }
}