using MediatR;
using UsersService.Core.Repositories;

namespace UsersService.Core.RequestHandlers.Users.v1.Queries.CheckPhoneNumber;

public class CheckPhoneNumberQueryHandler : IRequestHandler<CheckPhoneNumberQuery, CheckPhoneNumberResponse>
{
    private readonly IUserRepository _userRepository;

    public CheckPhoneNumberQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<CheckPhoneNumberResponse> Handle(CheckPhoneNumberQuery request, CancellationToken cancellationToken)
    {
        return new CheckPhoneNumberResponse
        {
            Taken = !string.IsNullOrWhiteSpace(request.PhoneNumber) &&
                    await _userRepository.CheckIfPhoneNumberIsTaken(request.PhoneNumber)
        };
    }
}