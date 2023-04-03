using AutoMapper;
using MediatR;
using UsersService.Core.Services.ExternalAuthServicesManager;

namespace UsersService.Core.RequestHandlers.Users.v1.Queries.GetExternalAuthServiceUserInfo;

/// <summary>
/// Request handler for <see cref="GetExternalAuthServiceUserInfoQuery"/>
/// </summary>
public class GetExternalAuthServiceUserInfoQueryHandler : IRequestHandler<GetExternalAuthServiceUserInfoQuery, GetExternalAuthServiceUserInfoResponse>
{
    private readonly IExternalAuthServicesManager _externalAuthServicesManager;

    private readonly IMapper _mapper;

    public GetExternalAuthServiceUserInfoQueryHandler(IExternalAuthServicesManager externalAuthServicesManager, IMapper mapper)
    {
        _externalAuthServicesManager = externalAuthServicesManager;
        _mapper = mapper;
    }
    
    public async Task<GetExternalAuthServiceUserInfoResponse> Handle(GetExternalAuthServiceUserInfoQuery request, CancellationToken cancellationToken)
    {
        var userInfo = await _externalAuthServicesManager.GetUserInfoAsync(request.ExternalAuthService,
            request.AuthorizationCode);

        return _mapper.Map<GetExternalAuthServiceUserInfoResponse>(userInfo);
    }
}