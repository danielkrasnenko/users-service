namespace UsersService.Domain.Entities;

public class UserBlock
{
    public DateTime BlockedAt { get; set; }

    public Guid InitiatorId { get; set; }
    public User Initiator { get; set; } = null!;

    public Guid BlockedUserId { get; set; }
    public User BlockedUser { get; set; } = null!;
}