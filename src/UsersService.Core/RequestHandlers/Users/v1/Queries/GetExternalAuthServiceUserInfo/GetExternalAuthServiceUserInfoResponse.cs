namespace UsersService.Core.RequestHandlers.Users.v1.Queries.GetExternalAuthServiceUserInfo;

public class GetExternalAuthServiceUserInfoResponse
{
    public string Id { get; set; } = string.Empty;

    public string? Email { get; set; } = string.Empty;

    public bool Registered { get; set; }
}