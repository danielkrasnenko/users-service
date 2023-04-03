using UsersService.Core.Services.AppleAuthService;
using UsersService.Core.Services.FacebookAuthService;
using UsersService.Core.Services.GoogleAuthService;
using UsersService.Domain.Enums;

namespace UsersService.Core.Services.ExternalAuthServicesManager;

public interface IExternalAuthServicesManager
{
    /// <summary>
    /// Get user info from specified external authentication service
    /// </summary>
    /// <param name="externalAuthService">External authentication service for getting information from</param>
    /// <param name="authCode">Authorization code for specified external authentication service</param>
    /// <returns>User info from external authentication service</returns>
    /// <exception cref="ArgumentOutOfRangeException">Invalid external authentication service</exception>
    Task<IExternalAuthServiceUserInfo> GetUserInfoAsync(ExternalAuthService externalAuthService, string authCode);

    /// <summary>
    /// Get user info from Apple
    /// </summary>
    /// <param name="authCode">Authorization code for specified external authentication service</param>
    /// <returns>User info from external authentication service</returns>
    Task<IAppleUserInfo> GetAppleUserInfoAsync(string authCode);
    
    /// <summary>
    /// Get user info from Google
    /// </summary>
    /// <param name="authCode">Authorization code for specified external authentication service</param>
    /// <returns>User info from external authentication service</returns>
    Task<IGoogleUserInfo> GetGoogleUserInfoAsync(string authCode);
    
    /// <summary>
    /// Get user info from Facebook
    /// </summary>
    /// <param name="authCode">Authorization code for specified external authentication service</param>
    /// <returns>User info from external authentication service</returns>
    Task<IFacebookUserInfo> GetFacebookUserInfoAsync(string authCode);

    /// <summary>
    /// Link a social login to User
    /// </summary>
    /// <param name="userId">The User ID for linking</param>
    /// <param name="externalAuthService">External authentication service to bind the user to</param>
    /// <param name="authCode">The authorization code for external authentication service</param>
    /// <returns>The Task that represents the asynchronous operation, containing the result of an operation</returns>
    Task LinkAsync(Guid userId, ExternalAuthService externalAuthService, string authCode);

    /// <summary>
    /// Link a social login to User
    /// </summary>
    /// <param name="userId">The User ID for linking</param>
    /// <param name="externalAuthService">External authentication service to bind the user to</param>
    /// <param name="userInfo">User Info from external authentication service</param>
    /// <returns>The Task that represents the asynchronous operation, containing the result of an operation</returns>
    Task LinkAsync(Guid userId, ExternalAuthService externalAuthService, IExternalAuthServiceUserInfo userInfo);

    /// <summary>
    /// Unlink a social login from User
    /// </summary>
    /// <param name="userId">The User ID for unbinding</param>
    /// <param name="externalAuthService">The external authentication service to unbind the user from</param>
    /// <returns>The Task that represents the asynchronous operation, containing the result of an operation</returns>
    Task<bool> UnlinkAsync(Guid userId, ExternalAuthService externalAuthService);
}