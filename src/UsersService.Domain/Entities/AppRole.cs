using Microsoft.AspNetCore.Identity;

namespace UsersService.Domain.Entities;

public class AppRole : IdentityRole<Guid>
{
    public override string Name { get; set; } = null!;

    public override string NormalizedName { get; set; } = null!;

    public List<UserAppRole> UserRoles { get; set; } = null!;
}