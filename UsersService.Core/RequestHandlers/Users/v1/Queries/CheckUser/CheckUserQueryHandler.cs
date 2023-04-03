using MediatR;
using UsersService.Core.Repositories;

namespace UsersService.Core.RequestHandlers.Users.v1.Queries.CheckUser;

public class CheckUserQueryHandler : IRequestHandler<CheckUserQuery, CheckUserResponse>
{
    private readonly IUserRepository _userRepository;

    public CheckUserQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<CheckUserResponse> Handle(CheckUserQuery request, CancellationToken cancellationToken)
    {
        return new CheckUserResponse
        {
            Exists = await _userRepository.Exists(request.UserId)
        };
    }
}