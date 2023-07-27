using MediatR;
using UsersService.Core.Utils.ExternalAuthServicesManager;
using UsersService.Core.Utils.FacebookAuthService;

namespace UsersService.Core.RequestHandlers.Users.v1.Queries.GetFacebookUserInfo;

public class GetFacebookUserInfoQueryHandler : IRequestHandler<GetFacebookUserInfoQuery, IFacebookUserInfo>
{
    private readonly IExternalAuthServicesManager _externalAuthServicesManager;

    public GetFacebookUserInfoQueryHandler(IExternalAuthServicesManager externalAuthServicesManager)
    {
        _externalAuthServicesManager = externalAuthServicesManager;
    }

    public Task<IFacebookUserInfo> Handle(GetFacebookUserInfoQuery request, CancellationToken cancellationToken)
    {
        return _externalAuthServicesManager.GetFacebookUserInfoAsync(request.AuthenticationCode);
    }
}