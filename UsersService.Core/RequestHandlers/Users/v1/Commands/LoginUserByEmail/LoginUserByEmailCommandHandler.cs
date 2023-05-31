using MediatR;
using SharedKernel.Services.AppClock;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Repositories;
using UsersService.Core.RequestHandlers.Users.v1.Commands.CreateAuthTokens;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;
using UsersService.Core.Resources.Users;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.LoginUserByEmail;

public class LoginUserByEmailCommandHandler : IRequestHandler<LoginUserByEmailCommand, AuthenticationDataResponse>
{
    private readonly IUserRepository _userRepository;

    private readonly IMediator _mediator;

    private readonly IAppClock _appClock;

    public LoginUserByEmailCommandHandler(IUserRepository userRepository, IMediator mediator, IAppClock appClock)
    {
        _userRepository = userRepository;
        _mediator = mediator;
        _appClock = appClock;
    }

    public async Task<AuthenticationDataResponse> Handle(LoginUserByEmailCommand request,
        CancellationToken cancellationToken)
    {
        var userId = await _userRepository.GetUserIdByConfirmedEmailAsync(request.Email);

        if (!userId.HasValue)
        {
            throw new BadRequestException(UserResources.EmailIsNotConfirmed);
        }

        await ValidateUserDataAsync(userId.Value, request.Password);

        await _userRepository.UpdateAsync(userId.Value, _appClock.CurrentTimestamp);

        return await _mediator.Send(new CreateAuthTokensCommand
            {
                UserId = userId.Value,
                DeviceId = request.DeviceId,
                DeviceName = request.DeviceName,
                LocationName = request.LocationName,
                IpAddress = request.IpAddress
            },
            cancellationToken);
    }

    private async Task ValidateUserDataAsync(Guid userId, string password)
    {
        var givenPasswordIsValid = await _userRepository.CheckPasswordAsync(userId, password);
        
        if (!givenPasswordIsValid)
        {
            throw new BadRequestException(UserResources.PasswordIsInvalid);
        }
    }
}