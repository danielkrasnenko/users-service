using System.Net;

namespace UsersService.Domain.Entities;

/// <summary>
/// Refresh Token model for refreshing Access token
/// </summary>
public class RefreshToken
{
    public Guid Id { get; set; }

    public string Value { get; set; } = null!;

    public Guid DeviceId { get; set; }

    public string DeviceName { get; set; } = null!;

    public string LocationName { get; set; } = null!;

    public IPAddress IpAddress { get; set; } = null!;

    public DateTime ExpirationDate { get; set; }

    public DateTime CreatedAt { get; set; }
    
    public DateTime LastModifiedAt { get; set; }

    public Guid UserId { get; set; }
    public AppUser User { get; set; } = null!;
}