namespace UsersService.Domain.Entities;

public class AppUserBlocking
{
    public Guid InitiatorId { get; set; }
    public AppUser Initiator { get; set; } = null!;

    public Guid BlockedUserId { get; set; }
    public AppUser BlockedUser { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
}