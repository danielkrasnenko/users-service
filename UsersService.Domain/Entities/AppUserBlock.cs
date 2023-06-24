namespace UsersService.Domain.Entities;

public class AppUserBlock
{
    public DateTime BlockedAt { get; set; }
    
    public Guid InitiatorId { get; set; }
    public AppUser Initiator { get; set; } = null!;

    public Guid BlockedUserId { get; set; }
    public AppUser BlockedUser { get; set; } = null!;
}