using Microsoft.AspNetCore.Identity;
using SharedKernel.Enums;

namespace UsersService.Domain.Entities;

/// <summary>
/// Application User Entity
/// </summary>
public class AppUser : IdentityUser<Guid>
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public AppUserStatus Status { get; set; } = AppUserStatus.Active;

    public Language SystemLanguage { get; set; } = Language.English;

    public DateTime RegisteredAt { get; set; }

    public List<AppUserBlocking> InitiatedUserBlocks { get; set; } = null!;

    public List<AppUserBlocking> ReceivedUserBlocks { get; set; } = null!;
}