using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using SharedKernel.Enums;
using SharedKernel.Services.UserAccessor;
using SharedKernel.Utils.Constants;

namespace UsersService.Infrastructure.Services.UserAccessor;

/// <summary>
/// Accessor for retrieving User information
/// </summary>
public class UserAccessor : IUserAccessor
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserAccessor(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        
        UserId = RetrieveUserId();
    }
    
    /// <summary>
    /// User ID retrieved from JWT
    /// </summary>
    public Guid UserId { get; }
    
    /// <summary>
    /// User roles retrieved from JWT
    /// </summary>
    public string[] Roles => ClaimsPrincipal.FindAll(c => c.Type == ClaimTypes.Role).Select(c => c.Value).ToArray() ?? throw new ApplicationException();
    
    /// <summary>
    /// Determines whether the user is authenticated based on data in HttpContext
    /// </summary>
    public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;

    /// <summary>
    /// Extracts the current Profile Type of the User 
    /// </summary>
    public ProfileType? ProfileType
    {
        get
        {
            if (_httpContextAccessor.HttpContext.Request.Headers.TryGetValue(HeaderKeys.ProfileType, out var profileTypeValue))
            {
                return Enum.Parse<ProfileType>(profileTypeValue.ToString(), true);
            }

            return null;
        }
    }

    /// <summary>
    /// Claims Principal retrieved from JWT
    /// </summary>
    public ClaimsPrincipal ClaimsPrincipal => _httpContextAccessor.HttpContext?.User ?? throw new ApplicationException();

    /// <summary>
    /// Figures out if User has a certain role
    /// </summary>
    /// <param name="role">User role</param>
    /// <returns>If user has the specified role</returns>
    public bool IsInRole(string role) => ClaimsPrincipal.IsInRole(role);

    private Guid RetrieveUserId()
    {
        var retrievedStringId = ClaimsPrincipal.FindFirst(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
        
        if (retrievedStringId is null)
        {
            throw new ApplicationException();
        }

        return Guid.Parse(retrievedStringId);
    }
}