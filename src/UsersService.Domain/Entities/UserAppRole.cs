using Microsoft.AspNetCore.Identity;

namespace UsersService.Domain.Entities;

public class UserAppRole : IdentityUserRole<Guid>
{
    public User User { get; set; } = null!;

    public AppRole Role { get; set; } = null!;
}