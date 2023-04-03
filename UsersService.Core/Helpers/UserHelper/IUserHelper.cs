using SharedKernel.Enums;

namespace UsersService.Core.Helpers.UserHelper;

public interface IUserHelper
{
    Task CheckUserStatusAsync(AppUserStatus status = AppUserStatus.Active);
}