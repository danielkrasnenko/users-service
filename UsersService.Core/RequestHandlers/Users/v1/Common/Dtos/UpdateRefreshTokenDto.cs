namespace UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;

public class UpdateRefreshTokenDto
{
    public string Value { get; set; } = string.Empty;
    
    public DateTime ExpirationDate { get; set; }

    public DateTime? LastModifiedAt { get; set; }
}