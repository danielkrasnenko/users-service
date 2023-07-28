using System.Net;

namespace UsersService.Core.Common.Dtos;

public class CreateRefreshTokenDto
{
    public string Value { get; set; } = null!;

    public Guid DeviceId { get; set; }

    public string DeviceName { get; set; } = null!;

    public string LocationName { get; set; } = null!;

    public IPAddress IpAddress { get; set; } = null!;

    public DateTime ExpirationDate { get; set; }

    public DateTime CreatedAt { get; set; }
    
    public DateTime LastModifiedAt { get; set; }

    public Guid UserId { get; set; }
}