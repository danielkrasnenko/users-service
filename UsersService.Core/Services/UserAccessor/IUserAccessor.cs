using System.Security.Claims;

namespace UsersService.Core.Services.UserAccessor;

/// <summary>
/// Service for working with User Identity
/// </summary>
public interface IUserAccessor
{
    public Guid UserId { get; }

    public string[] Roles { get; }

    public bool IsAuthenticated { get; }

    public ClaimsPrincipal ClaimsPrincipal { get; }

    public bool IsInRole(string role);

}