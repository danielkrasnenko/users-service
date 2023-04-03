using MediatR;
using UsersService.Core.Repositories;

namespace UsersService.Core.RequestHandlers.Users.v1.Queries.CheckEmail;

public class CheckEmailQueryHandler : IRequestHandler<CheckEmailQuery, CheckEmailResponse>
{
    private readonly IUserRepository _userRepository;

    public CheckEmailQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<CheckEmailResponse> Handle(CheckEmailQuery request, CancellationToken cancellationToken)
    {
        return new CheckEmailResponse
        {
            IsTaken = await _userRepository.CheckIfEmailIsTakenAsync(request.Email)
        };
    }
}