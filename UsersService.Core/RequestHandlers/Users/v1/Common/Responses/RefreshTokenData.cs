namespace UsersService.Core.RequestHandlers.Users.v1.Common.Responses;

public class RefreshTokenData
{
    public Guid Id { get; set; }

    public string Value { get; set; } = string.Empty;

    public Guid DeviceId { get; set; }

    public DateTime ExpirationDate { get; set; }

    public DateTime CreatedAt { get; set; }
    
    public DateTime? LastModifiedAt { get; set; }

    public Guid UserId { get; set; }

    public List<string> UserRoles { get; set; } = null!;
}