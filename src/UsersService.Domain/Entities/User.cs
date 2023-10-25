using Microsoft.AspNetCore.Identity;
using SharedKernel.Enums;

namespace UsersService.Domain.Entities;

/// <summary>
/// Application User Entity
/// </summary>
public class User : IdentityUser<Guid>
{
    public string Name { get; set; } = null!;

    public override string Email { get; set; } = null!;

    public override string PhoneNumber { get; set; } = null!;

    public UserStatus Status { get; set; } = UserStatus.Active;

    public Language Language { get; set; } = Language.English;

    public DateTime LastLoggedInAt { get; set; }

    public DateTime RegisteredAt { get; set; }

    public Guid? InviterId { get; set; }
    public User? Inviter { get; set; }

    public List<UserLogin> Logins { get; set; } = null!;

    public List<UserAppRole> UserRoles { get; set; } = null!;

    public List<User> InvitedUsers { get; set; } = null!;

    public List<UserBlock> InitiatedUserBlocks { get; set; } = null!;

    public List<UserBlock> ReceivedUserBlocks { get; set; } = null!;

    public List<RefreshToken> RefreshTokens { get; set; } = null!;
}