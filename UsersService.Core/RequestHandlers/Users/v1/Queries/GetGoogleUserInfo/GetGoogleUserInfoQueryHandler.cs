using MediatR;
using UsersService.Core.Utils.ExternalAuthServicesManager;
using UsersService.Core.Utils.GoogleAuthService;

namespace UsersService.Core.RequestHandlers.Users.v1.Queries.GetGoogleUserInfo;

public class GetGoogleUserInfoQueryHandler : IRequestHandler<GetGoogleUserInfoQuery, IGoogleUserInfo>
{
    private readonly IExternalAuthServicesManager _externalAuthServicesManager;

    public GetGoogleUserInfoQueryHandler(IExternalAuthServicesManager externalAuthServicesManager)
    {
        _externalAuthServicesManager = externalAuthServicesManager;
    }

    public Task<IGoogleUserInfo> Handle(GetGoogleUserInfoQuery request, CancellationToken cancellationToken)
    {
        return _externalAuthServicesManager.GetGoogleUserInfoAsync(request.AuthenticationCode);
    }
}