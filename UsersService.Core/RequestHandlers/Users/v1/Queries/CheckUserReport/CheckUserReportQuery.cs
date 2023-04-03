using MediatR;

namespace UsersService.Core.RequestHandlers.Users.v1.Queries.CheckUserReport;

public class CheckUserReportQuery : IRequest<CheckUserReportResponse>
{
    public Guid ReportedUserId { get; set; }
}