using UsersService.Core.Mappings;
using UsersService.Domain.Entities;

namespace UsersService.Core.RequestHandlers.Users.v1.Common.Responses;

public class RefreshTokenResponse : IMapFrom<RefreshToken>
{
    public long Id { get; set; }
    
    public string Value { get; set; } = string.Empty;
    
    public Guid DeviceId { get; set; }

    public DateTime ExpirationDate { get; set; }

    public DateTime CreatedAt { get; set; }
    
    public DateTime? LastModifiedAt { get; set; }

    public Guid OwnerId { get; set; }
}