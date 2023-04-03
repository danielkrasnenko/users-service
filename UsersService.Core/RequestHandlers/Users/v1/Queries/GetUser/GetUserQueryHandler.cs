using MediatR;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Core.Services.UserAccessor;

namespace UsersService.Core.RequestHandlers.Users.v1.Queries.GetUser;

public class GetUserQueryHandler : IRequestHandler<GetUserQuery, UserDto>
{
    private readonly IUserRepository _userRepository;

    private readonly IUserAccessor _userAccessor;
    
    public GetUserQueryHandler(IUserRepository userRepository, IUserAccessor userAccessor)
    {
        _userRepository = userRepository;
        _userAccessor = userAccessor;
    }

    public Task<UserDto> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        return _userRepository.GetAsync(_userAccessor.UserId);
    }
}