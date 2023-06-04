using Microsoft.AspNetCore.Identity;

namespace UsersService.Domain.Entities;

public class AppRole : IdentityRole<Guid>
{
    public List<AppUserRole> UserRoles { get; set; } = null!;
}