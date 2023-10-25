using Microsoft.AspNetCore.Identity;
using UsersService.Domain.Enums;

namespace UsersService.Domain.Entities;

public class UserLogin : IdentityUserLogin<Guid>
{
    public ExternalAuthService ExternalAuthService { get; set; }

    public User User { get; set; } = null!;
}