using MediatR;
using UsersService.Core.Repositories;
using UsersService.Core.Utils.ExternalAuthServicesManager;

namespace UsersService.Core.RequestHandlers.Users.v1.Queries.GetExternalAuthServiceUserInfo;

/// <summary>
/// Request handler for <see cref="GetExternalAuthServiceUserInfoQuery"/>
/// </summary>
public class GetExternalAuthServiceUserInfoQueryHandler : IRequestHandler<GetExternalAuthServiceUserInfoQuery, GetExternalAuthServiceUserInfoResponse>
{
    private readonly IUserRepository _userRepository;

    private readonly IExternalAuthServicesManager _externalAuthServicesManager;

    public GetExternalAuthServiceUserInfoQueryHandler(IUserRepository userRepository, IExternalAuthServicesManager externalAuthServicesManager)
    {
        _userRepository = userRepository;
        _externalAuthServicesManager = externalAuthServicesManager;
    }

    public async Task<GetExternalAuthServiceUserInfoResponse> Handle(GetExternalAuthServiceUserInfoQuery request, CancellationToken cancellationToken)
    {
        var userInfo = await _externalAuthServicesManager.GetUserInfoAsync(request.ExternalAuthService,
            request.AuthorizationCode);

        return new GetExternalAuthServiceUserInfoResponse
        {
            Id = userInfo.Id,
            Email = userInfo.Email,
            Registered = await _userRepository.ExistsAsync(request.ExternalAuthService, userInfo.Id)
        };
    }
}