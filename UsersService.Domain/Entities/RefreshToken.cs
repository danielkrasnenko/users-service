namespace UsersService.Domain.Entities;

/// <summary>
/// Refresh Token model for refreshing Access token
/// </summary>
public class RefreshToken
{
    public long Id { get; set; }
    
    public string Value { get; set; } = string.Empty;
    
    public Guid DeviceId { get; set; }

    public DateTime ExpirationDate { get; set; }

    public DateTime CreatedAt { get; set; }
    
    public DateTime? LastModifiedAt { get; set; }

    public Guid OwnerId { get; set; }
    public AppUser Owner { get; set; } = null!;
}