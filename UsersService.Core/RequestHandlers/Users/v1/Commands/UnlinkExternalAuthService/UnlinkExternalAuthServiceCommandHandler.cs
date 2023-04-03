using MediatR;
using UsersService.Core.Helpers.UserHelper;
using UsersService.Core.Services.ExternalAuthServicesManager;
using UsersService.Core.Services.UserAccessor;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.UnlinkExternalAuthService;

public class UnlinkExternalAuthServiceCommandHandler : IRequestHandler<UnlinkExternalAuthServiceCommand>
{
    private readonly IExternalAuthServicesManager _externalAuthServicesManager;

    private readonly IUserAccessor _userAccessor;
    
    private readonly IUserHelper _userHelper;

    public UnlinkExternalAuthServiceCommandHandler(IExternalAuthServicesManager externalAuthServicesManager, IUserAccessor userAccessor, IUserHelper userHelper)
    {
        _externalAuthServicesManager = externalAuthServicesManager;
        _userAccessor = userAccessor;
        _userHelper = userHelper;
    }

    public async Task<Unit> Handle(UnlinkExternalAuthServiceCommand request, CancellationToken cancellationToken)
    {
        await _userHelper.CheckUserStatusAsync();

        await _externalAuthServicesManager.UnlinkAsync(_userAccessor.UserId, request.ExternalAuthService);

        return Unit.Value;
    }
}