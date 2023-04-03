using MediatR;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;
using UsersService.Core.Services.UserAccessor;

namespace UsersService.Core.RequestHandlers.Users.v1.Queries.GetExternalAuthServices;

public class GetExternalAuthServicesQueryHandler : IRequestHandler<GetExternalAuthServicesQuery, IEnumerable<GetExternalAuthServiceResponse>>
{
    private readonly IUserRepository _userRepository;

    private readonly IUserAccessor _userAccessor;

    public GetExternalAuthServicesQueryHandler(IUserRepository userRepository, IUserAccessor userAccessor)
    {
        _userRepository = userRepository;
        _userAccessor = userAccessor;
    }

    public async Task<IEnumerable<GetExternalAuthServiceResponse>> Handle(GetExternalAuthServicesQuery request, CancellationToken cancellationToken)
    {
        return await _userRepository.GetExternalAuthServicesAsync(_userAccessor.UserId);
    }
}