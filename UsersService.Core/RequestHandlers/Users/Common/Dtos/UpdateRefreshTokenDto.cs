namespace UsersService.Core.RequestHandlers.Users.Common.Dtos;

public class UpdateRefreshTokenDto
{
    public string Value { get; set; } = string.Empty;
    
    public DateTime ExpiresAt { get; set; }

    public DateTime? LastModifiedAt { get; set; }
}