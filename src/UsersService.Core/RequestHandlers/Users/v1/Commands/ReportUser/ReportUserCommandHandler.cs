using MediatR;
using SharedKernel.Services.AppClock;
using SharedKernel.Services.UserAccessor;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Helpers.UserHelper;
using UsersService.Core.Repositories;
using UsersService.Core.Resources.Users;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ReportUser;

public class ReportUserCommandHandler : IRequestHandler<ReportUserCommand>
{
    private readonly IUserReportRepository _userReportRepository;

    private readonly IUserAccessor _userAccessor;
    
    private readonly IUserHelper _userHelper;

    private readonly IAppClock _appClock;

    public ReportUserCommandHandler(
        IUserReportRepository userReportRepository,
        IUserAccessor userAccessor,
        IUserHelper userHelper,
        IAppClock appClock)
    {
        _userReportRepository = userReportRepository;
        _userAccessor = userAccessor;
        _userHelper = userHelper;
        _appClock = appClock;
    }

    public async Task<Unit> Handle(ReportUserCommand request, CancellationToken cancellationToken)
    {
        await _userHelper.CheckUserStatusAsync();

        ValidateUseForReporting(request.UserForReportingId);

        await CheckReportAsync(_userAccessor.UserId, request.UserForReportingId);

        await _userReportRepository.CreateAsync(_userAccessor.UserId, request.UserForReportingId, request.Reason,
            _appClock.CurrentTimestamp);

        return Unit.Value;
    }

    private void ValidateUseForReporting(Guid userForReportingId)
    {
        if (_userAccessor.UserId == userForReportingId)
        {
            throw new BadRequestException(UserResources.DataIsInvalid);
        }
    }

    private async Task CheckReportAsync(Guid initiatorId, Guid userForReportingId)
    {
        if (await _userReportRepository.ExistsAsync(initiatorId, userForReportingId))
        {
            throw new BadRequestException(UserResources.UserReportHasAlreadyBeenSent);
        }
    }
}