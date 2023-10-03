namespace UsersService.Core.RequestHandlers.Users.v1.Common.Responses;

public class RefreshTokenResponse
{
    public string Value { get; set; } = string.Empty;

    public Guid DeviceId { get; set; }

    public DateTime ExpirationDate { get; set; }

    public DateTime? LastModifiedAt { get; set; }

    public Guid UserId { get; set; }
}