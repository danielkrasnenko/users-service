using SharedKernel.Enums;
using UsersService.Core.Common.Interfaces;

namespace UsersService.Core.Common.Dtos;

public class UserStateWithEmailDto : IUserState
{
    public Guid Id { get; set; }

    public string Email { get; set; } = null!;

    public UserStatus Status { get; set; }
}