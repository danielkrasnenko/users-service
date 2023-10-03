using Microsoft.AspNetCore.Identity;
using UsersService.Domain.Enums;

namespace UsersService.Domain.Entities;

public class AppUserLogin : IdentityUserLogin<Guid>
{
    public ExternalAuthService ExternalAuthService { get; set; }

    public AppUser User { get; set; } = null!;
}