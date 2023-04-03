using MediatR;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Helpers.UserHelper;
using UsersService.Core.Repositories;
using UsersService.Core.Resources.Users;
using UsersService.Core.Services.UserAccessor;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ChangePassword;

public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand>
{
    private readonly IUserRepository _userRepository;

    private readonly IUserAccessor _userAccessor;
    
    private readonly IUserHelper _userHelper;

    public ChangePasswordCommandHandler(IUserRepository userRepository, IUserAccessor userAccessor, IUserHelper userHelper)
    {
        _userRepository = userRepository;
        _userAccessor = userAccessor;
        _userHelper = userHelper;
    }

    public async Task<Unit> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        await _userHelper.CheckUserStatusAsync();
        
        if (!await _userRepository.CheckPasswordAsync(_userAccessor.UserId, request.CurrentPassword))
        {
            throw new BadRequestException(UserResources.PasswordIsInvalid);
        }

        if (!await _userRepository.ChangePasswordAsync(_userAccessor.UserId, request.CurrentPassword,
                request.NewPassword))
        {
            throw new BadRequestException(UserResources.CouldNotChangePassword);
        }
        
        return Unit.Value;
    }
}