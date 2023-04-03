namespace UsersService.Core.Services.ExternalAuthServicesManager;

/// <summary>
/// User information from external auth services
/// </summary>
public interface IExternalAuthServiceUserInfo
{
    public string Id { get; set; }

    public string? Email { get; set; }
}