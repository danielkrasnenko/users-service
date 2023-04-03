using SharedKernel.Enums;
using UsersService.Core.Exceptions.Web;
using UsersService.Core.Repositories;
using UsersService.Core.Services.UserAccessor;

namespace UsersService.Core.Helpers.UserHelper;

public class UserHelper : IUserHelper
{
    private readonly IUserRepository _userRepository;

    private readonly IUserAccessor _userAccessor;

    public UserHelper(IUserRepository userRepository, IUserAccessor userAccessor)
    {
        _userRepository = userRepository;
        _userAccessor = userAccessor;
    }

    public async Task CheckUserStatusAsync(AppUserStatus status = AppUserStatus.Active)
    {
        if (!await _userRepository.CheckStatusAsync(_userAccessor.UserId, status))
        {
            throw new ForbiddenException();
        }
    }
}