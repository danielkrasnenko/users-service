using MediatR;
using UsersService.Core.Services.AppleAuthService;
using UsersService.Core.Services.ExternalAuthServicesManager;

namespace UsersService.Core.RequestHandlers.Users.v1.Queries.GetAppleUserInfo;

public class GetAppleUserInfoQueryHandler : IRequestHandler<GetAppleUserInfoQuery, IAppleUserInfo>
{
    private readonly IExternalAuthServicesManager _externalAuthServicesManager;

    public GetAppleUserInfoQueryHandler(IExternalAuthServicesManager externalAuthServicesManager)
    {
        _externalAuthServicesManager = externalAuthServicesManager;
    }

    public Task<IAppleUserInfo> Handle(GetAppleUserInfoQuery request, CancellationToken cancellationToken)
    {
        return _externalAuthServicesManager.GetAppleUserInfoAsync(request.AuthenticationCode);
    }
}