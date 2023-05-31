namespace UsersService.Domain.Entities;

// TODO FUTURE: Move to Reporting Service
public class AppUserReport
{
    public string Reason { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public Guid InitiatorId { get; set; }
    public AppUser Initiator { get; set; } = null!;

    public Guid ReportedUserId { get; set; }
    public AppUser ReportedUser { get; set; } = null!;
}