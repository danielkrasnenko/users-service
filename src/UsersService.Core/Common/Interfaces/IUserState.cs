using SharedKernel.Enums;

namespace UsersService.Core.Common.Interfaces;

public interface IUserState
{
    UserStatus Status { get; set; }
}