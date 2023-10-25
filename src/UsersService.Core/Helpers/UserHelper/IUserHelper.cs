using SharedKernel.Enums;

namespace UsersService.Core.Helpers.UserHelper;

public interface IUserHelper
{
    Task CheckUserStatusAsync(UserStatus status = UserStatus.Active);
}