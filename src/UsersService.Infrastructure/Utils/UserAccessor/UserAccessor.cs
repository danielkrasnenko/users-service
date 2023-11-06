using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using SharedKernel.Enums;
using SharedKernel.Exceptions.Web;
using SharedKernel.Services.UserAccessor;
using SharedKernel.Types;
using SharedKernel.Utils.Constants;
using UsersService.Core.Resources.Exceptions;

namespace UsersService.Infrastructure.Utils.UserAccessor;

/// <summary>
/// Accessor for retrieving User information
/// </summary>
public class UserAccessor : IUserAccessor
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserAccessor(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));

        _userId = RetrieveUserId();
    }

    /// <summary>
    /// User ID retrieved from JWT
    /// </summary>
    private readonly Guid? _userId;
    public Guid UserId =>
        _userId ?? throw new UnauthorizedException(ExceptionResources.UnauthorizedExceptionMessage);

    /// <summary>
    /// User roles retrieved from JWT
    /// </summary>
    public string[] Roles => ClaimsPrincipal.FindAll(c => c.Type == ClaimTypes.Role).Select(c => c.Value).ToArray();

    /// <summary>
    /// User's device ID
    /// </summary>
    /// <exception cref="UnauthorizedException">if user is not authenticated</exception>
    public Guid DeviceId
    {
        get
        {
            var deviceIdString = ClaimsPrincipal.FindFirst(c => c.Type == JwtCustomClaimName.DeviceIdClaimName)?.Value;

            if (deviceIdString is null || !Guid.TryParse(deviceIdString, out var deviceId))
            {
                throw new UnauthorizedException(ExceptionResources.UnauthorizedExceptionMessage);
            }

            return deviceId;
        }
    }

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
            if (_httpContextAccessor.HttpContext is not null &&
                _httpContextAccessor.HttpContext.Request.Headers.TryGetValue(HeaderKeys.ProfileType, out var profileTypeValue))
            {
                return Enum.Parse<ProfileType>(profileTypeValue.ToString(), true);
            }

            return null;
        }
    }

    /// <summary>
    /// Claims Principal retrieved from JWT
    /// </summary>
    public ClaimsPrincipal ClaimsPrincipal => _httpContextAccessor.HttpContext?.User ??
                                              throw new UnauthorizedException(ExceptionResources.UnauthorizedExceptionMessage);

    /// <summary>
    /// Figures out if User has a certain role
    /// </summary>
    /// <param name="role">User role</param>
    /// <returns>If user has the specified role</returns>
    public bool IsInRole(string role) => ClaimsPrincipal.IsInRole(role);

    private Guid? RetrieveUserId()
    {
        var retrievedStringId = ClaimsPrincipal.FindFirst(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

        return retrievedStringId is null
            ? null
            : Guid.Parse(retrievedStringId);
    }
}