using MediatR;
using SharedKernel.Services.UserAccessor;
using UsersService.Core.Helpers.UserHelper;
using UsersService.Core.Utils.ExternalAuthServicesManager;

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
        await _userHelper.CheckCurrentUserStatusAsync();

        await _externalAuthServicesManager.UnlinkAsync(_userAccessor.UserId, request.ExternalAuthService);

        return Unit.Value;
    }
}