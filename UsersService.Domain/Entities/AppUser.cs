using Microsoft.AspNetCore.Identity;
using SharedKernel.Enums;

namespace UsersService.Domain.Entities;

/// <summary>
/// Application User Entity
/// </summary>
public class AppUser : IdentityUser<Guid>
{
    public string Name { get; set; } = string.Empty;

    public override string? UserName { get; set; }

    public override string? NormalizedUserName { get; set; }

    public AppUserStatus Status { get; set; } = AppUserStatus.Active;

    public Language Language { get; set; } = Language.English;

    public DateTime LastLoggedInAt { get; set; }

    public DateTime RegisteredAt { get; set; }

    public Guid? InviterId { get; set; }
    public AppUser? Inviter { get; set; }

    public List<AppUserLogin> Logins { get; set; } = null!;

    public List<AppUserRole> UserRoles { get; set; } = null!;

    public List<AppUser> InvitedUsers { get; set; } = null!;

    public List<AppUserBlock> InitiatedUserBlocks { get; set; } = null!;

    public List<AppUserBlock> ReceivedUserBlocks { get; set; } = null!;

    // public List<AppUserReport> InitiatedUserReports { get; set; } = null!;

    // public List<AppUserReport> ReceivedUserReports { get; set; } = null!;

    public List<RefreshToken> RefreshTokens { get; set; } = null!;
}