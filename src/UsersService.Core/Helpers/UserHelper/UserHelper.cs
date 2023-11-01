using SharedKernel.Enums;
using SharedKernel.Exceptions.Base;
using SharedKernel.Exceptions.Web;
using SharedKernel.Services.UserAccessor;
using UsersService.Core.Common.Interfaces;
using UsersService.Core.Repositories;
using UsersService.Core.Resources.Exceptions;
using UsersService.Core.Resources.Users;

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

    public static void CheckUserState(IUserState userState)
    {
        CheckUserState(userState.Status);
    }

    public static void CheckUserState(UserStatus userStatus)
    {
        switch (userStatus)
        {
            case UserStatus.Suspended:
                throw new ForbiddenException(UserResources.UserIsSuspended);
            case UserStatus.Deleted:
                throw new ForbiddenException(UserResources.UserIsDeleted);
            case UserStatus.Active:
                break;
            default:
                throw new InvalidApplicationStateException(ExceptionResources.ApplicationInvalidState);
        }
    }

    public async Task CheckCurrentUserStatusAsync()
    {
        var userStatus = await _userRepository.GetStatusAsync(_userAccessor.UserId);

        CheckUserState(userStatus);
    }
}