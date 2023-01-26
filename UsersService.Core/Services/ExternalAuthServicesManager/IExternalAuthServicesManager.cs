using Microsoft.AspNetCore.Identity;
using UsersService.Domain.Entities;
using UsersService.Domain.Enums;

namespace UsersService.Core.Services.ExternalAuthServicesManager;

public interface IExternalAuthServicesManager
{
    Task<IExternalAuthServiceUserInfo> GetUserInfoAsync(ExternalAuthService externalAuthService, string accessToken);

    Task<IdentityResult> BindUserAsync(AppUser user, ExternalAuthService externalAuthService, string accessToken);

    Task<IdentityResult> UnbindUserAsync(AppUser user, ExternalAuthService externalAuthService);
}