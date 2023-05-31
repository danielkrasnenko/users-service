using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UsersService.Core.RequestHandlers.Users.v1.Commands.AddInviter;
using UsersService.Core.RequestHandlers.Users.v1.Commands.BlockUser;
using UsersService.Core.RequestHandlers.Users.v1.Commands.ChangeEmail;
using UsersService.Core.RequestHandlers.Users.v1.Commands.ChangePassword;
using UsersService.Core.RequestHandlers.Users.v1.Commands.ChangePhoneNumber;
using UsersService.Core.RequestHandlers.Users.v1.Commands.ConfirmEmail;
using UsersService.Core.RequestHandlers.Users.v1.Commands.LinkExternalAuthService;
using UsersService.Core.RequestHandlers.Users.v1.Commands.LoginUserByEmail;
using UsersService.Core.RequestHandlers.Users.v1.Commands.LoginUserByPhoneNumber;
using UsersService.Core.RequestHandlers.Users.v1.Commands.LoginUserViaExternalService;
using UsersService.Core.RequestHandlers.Users.v1.Commands.RefreshAccessToken;
using UsersService.Core.RequestHandlers.Users.v1.Commands.RegisterUser;
using UsersService.Core.RequestHandlers.Users.v1.Commands.ReportUser;
using UsersService.Core.RequestHandlers.Users.v1.Commands.ResetPasswordByEmail;
using UsersService.Core.RequestHandlers.Users.v1.Commands.ResetPasswordByPhoneNumber;
using UsersService.Core.RequestHandlers.Users.v1.Commands.SendEmailConfirmationCode;
using UsersService.Core.RequestHandlers.Users.v1.Commands.SendPasswordResetCodeToEmail;
using UsersService.Core.RequestHandlers.Users.v1.Commands.SendPasswordResetCodeToPhoneNumber;
using UsersService.Core.RequestHandlers.Users.v1.Commands.SendPhoneNumberConfirmationCode;
using UsersService.Core.RequestHandlers.Users.v1.Commands.UnblockUser;
using UsersService.Core.RequestHandlers.Users.v1.Commands.UnlinkExternalAuthService;
using UsersService.Core.RequestHandlers.Users.v1.Commands.UpdateUser;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;
using UsersService.Core.RequestHandlers.Users.v1.Queries.CheckEmail;
using UsersService.Core.RequestHandlers.Users.v1.Queries.CheckPhoneNumber;
using UsersService.Core.RequestHandlers.Users.v1.Queries.CheckUser;
using UsersService.Core.RequestHandlers.Users.v1.Queries.CheckUserReport;
using UsersService.Core.RequestHandlers.Users.v1.Queries.GetAppleUserInfo;
using UsersService.Core.RequestHandlers.Users.v1.Queries.GetExternalAuthServices;
using UsersService.Core.RequestHandlers.Users.v1.Queries.GetExternalAuthServiceUserInfo;
using UsersService.Core.RequestHandlers.Users.v1.Queries.GetFacebookUserInfo;
using UsersService.Core.RequestHandlers.Users.v1.Queries.GetGoogleUserInfo;
using UsersService.Core.RequestHandlers.Users.v1.Queries.GetUser;
using UsersService.Core.Services.AppleAuthService;
using UsersService.Core.Services.FacebookAuthService;
using UsersService.Core.Services.GoogleAuthService;

namespace UsersService.Web.Controllers.Mobile.v1;

/// <summary>
/// Users Controller
/// </summary>
[Route("api/users-svc/mobile/v{version:apiVersion}/users")]
[ApiVersion("1.0")]
public class UsersController : ApiController
{
    public UsersController(ISender sender) : base(sender)
    {
    }

    /// <summary>
    /// Get current user info
    /// </summary>
    /// <returns>User info</returns>
    [HttpGet("user/info")]
    public Task<UserDto> GetUser() => Sender.Send(new GetUserQuery());
    
    /// <summary>
    /// Get user information from specified external authentication service
    /// </summary>
    /// <param name="query">External authentication service and access token to it</param>
    /// <returns>User info from specified external authentication service</returns>
    [HttpGet("user/info/external-service")]
    public Task<GetExternalAuthServiceUserInfoResponse> GetExternalAuthServiceUserInfo(
        [FromQuery] GetExternalAuthServiceUserInfoQuery query) => Sender.Send(query);

    /// <summary>
    /// Get user information from Apple
    /// </summary>
    /// <param name="query">Authorization Code</param>
    /// <returns>User data</returns>
    [HttpGet("user/info/apple")]
    public Task<IAppleUserInfo> GetAppleUserInfo([FromQuery] GetAppleUserInfoQuery query) => Sender.Send(query);
    
    /// <summary>
    /// Get user information from Google
    /// </summary>
    /// <param name="query">Authorization Code</param>
    /// <returns>User data</returns>
    [HttpGet("user/info/google")]
    public Task<IGoogleUserInfo> GetGoogleUserInfo([FromQuery] GetGoogleUserInfoQuery query) => Sender.Send(query);
    
    /// <summary>
    /// Get user information from Facebook
    /// </summary>
    /// <param name="query">Authorization Code</param>
    /// <returns>User data</returns>
    [HttpGet("user/info/facebook")]
    public Task<IFacebookUserInfo> GetFacebookUserInfo([FromQuery] GetFacebookUserInfoQuery query) => Sender.Send(query);

    /// <summary>
    /// Check if an email is already taken
    /// </summary>
    /// <param name="query">Email to check</param>
    /// <returns>Whether an email is taken or not</returns>
    [HttpGet("email-check")]
    [AllowAnonymous]
    public Task<CheckEmailResponse> CheckEmail([FromQuery] CheckEmailQuery query) => Sender.Send(query);

    /// <summary>
    /// Check if a phone number is already taken
    /// </summary>
    /// <param name="query">Phone number to check</param>
    /// <returns>Whether a phone number is taken or not</returns>
    [HttpGet("phone-number-check")]
    [AllowAnonymous]
    public Task<CheckPhoneNumberResponse> CheckPhoneNumber([FromQuery] CheckPhoneNumberQuery query) => Sender.Send(query);

    /// <summary>
    /// Check if a user exists
    /// </summary>
    /// <param name="query">User ID</param>
    /// <returns>Whether a user exists</returns>
    [HttpGet("{userId:guid}/check")]
    [AllowAnonymous]
    public Task<CheckUserResponse> CheckUser([FromRoute] CheckUserQuery query) => Sender.Send(query);

    /// <summary>
    /// Update user
    /// </summary>
    /// <param name="command">User data to update</param>
    /// <returns>Updated user data</returns>
    [HttpPut("user")]
    public Task<UserDto> UpdateUser([FromBody] UpdateUserCommand command) => Sender.Send(command);

    /// <summary>
    /// Block a user
    /// </summary>
    /// <param name="command">User ID to block</param>
    [HttpPost("{userForBlockingId:guid}/block")]
    public Task BlockUser([FromRoute] BlockUserCommand command) => Sender.Send(command);

    /// <summary>
    /// Unblock a user
    /// </summary>
    /// <param name="command">User ID to unblock</param>
    [HttpDelete("{blockedUserId:guid}/unblock")]
    public Task UnblockUser([FromRoute] UnblockUserCommand command) => Sender.Send(command);

    /// <summary>
    /// Check if user already received a report from the current user
    /// </summary>
    /// <param name="query">Reported user ID</param>
    /// <returns>Result of the check request</returns>
    [Obsolete("Will be transferred to Reporting Service")]
    [HttpGet("{reportedUserId:guid}/report/check")]
    public Task<CheckUserReportResponse> CheckUserReport([FromRoute] CheckUserReportQuery query) => Sender.Send(query);

    /// <summary>
    /// Report a user
    /// </summary>
    /// <param name="userForReportingId">User ID to report</param>
    /// <param name="command">Reason of the report</param>
    [Obsolete("Will be transferred to Reporting Service")]
    [HttpPost("{userForReportingId:guid}/report")]
    public Task ReportUser([FromRoute] Guid userForReportingId, [FromBody] ReportUserCommand command)
    {
        command.UserForReportingId = userForReportingId;
        return Sender.Send(command);
    }
    
    /// <summary>
    /// Add an inviter
    /// </summary>
    /// <param name="command">Inviter ID</param>
    [HttpPut("user/inviter")]
    public Task AddInviter([FromBody] AddInviterCommand command) => Sender.Send(command);

    /// <summary>
    /// Register a user in the app, optionally via an external authentication
    /// </summary>
    /// <param name="command">User data for registration</param>
    /// <returns>Access and Refresh tokens with their expiration dates, device ID</returns>
    [HttpPost("auth/register")]
    [AllowAnonymous]
    public Task<AuthenticationDataResponse> RegisterUser([FromBody] RegisterUserCommand command) => Sender.Send(command);
    
    /// <summary>
    /// Login by email
    /// </summary>
    /// <param name="command">User data to login to the app</param>
    /// <returns>Access and Refresh tokens with their expiration dates, device ID</returns>
    [HttpPost("auth/login/email")]
    [AllowAnonymous]
    public Task<AuthenticationDataResponse> LoginUserByEmail([FromBody] LoginUserByEmailCommand command) => Sender.Send(command);

    /// <summary>
    /// Login by phone number
    /// </summary>
    /// <param name="command">User data to login in the app</param>
    /// <returns>Access and Refresh tokens with their expiration dates, device ID</returns>
    [HttpPost("auth/login/phone-number")]
    [AllowAnonymous]
    public Task<AuthenticationDataResponse> LoginUserByPhoneNumber([FromBody] LoginUserByPhoneNumberCommand command) => Sender.Send(command);
    
    /// <summary>
    /// Login a user via a supported external authentication service
    /// </summary>
    /// <param name="command">External authentication service, its access token and an optional refresh token if exists on a device</param>
    /// <returns>Access and Refresh tokens with their expiration dates, device ID</returns>
    [HttpPost("auth/login/external-service")]
    [AllowAnonymous]
    public Task<AuthenticationDataResponse> LoginUserViaExternalAuthService([FromBody] LoginUserViaExternalServiceCommand command) =>
        Sender.Send(command);
    
    /// <summary>
    /// Refresh access token using refresh token for further access to guarded endpoints
    /// </summary>
    /// <param name="command">Expired Access token and Refresh token</param>
    /// <returns>New Access token</returns>
    [HttpPost("auth/refresh")]
    [AllowAnonymous]
    public Task<RefreshAccessTokenResponse> RefreshAccessToken([FromBody] RefreshAccessTokenCommand command) =>
        Sender.Send(command);

    /// <summary>
    /// Send email confirmation code
    /// </summary>
    /// <param name="command">Email for sending code to</param>
    [HttpPost("auth/email-confirmation-code/send")]
    [AllowAnonymous]
    public Task SendEmailConfirmationCode([FromBody] SendEmailConfirmationCodeCommand command) => Sender.Send(command);
    
    /// <summary>
    /// Send phone number confirmation code
    /// </summary>
    /// <param name="command">Phone number for sending code to</param>
    [HttpPost("auth/phone-number-confirmation-code/send")]
    [AllowAnonymous]
    public Task SendPhoneNumberConfirmationCode([FromBody] SendPhoneNumberConfirmationCodeCommand command) => Sender.Send(command);

    /// <summary>
    /// Confirm email
    /// </summary>
    /// <param name="command">Confirmation code</param>
    [HttpPatch("auth/confirm-email")]
    public Task ConfirmEmail([FromBody] ConfirmEmailCommand command) => Sender.Send(command);
    
    /// <summary>
    /// Change email
    /// </summary>
    /// <param name="command">New email with confirmation code</param>
    [HttpPatch("auth/email")]
    public Task ChangeEmail([FromBody] ChangeEmailCommand command) => Sender.Send(command);

    /// <summary>
    /// Change phone number
    /// </summary>
    /// <param name="command">New phone number with confirmation code</param>
    [HttpPatch("auth/phone-number")]
    public Task ChangePhoneNumber([FromBody] ChangePhoneNumberCommand command) => Sender.Send(command);

    /// <summary>
    /// Change password
    /// </summary>
    /// <param name="command">Data for changing password</param>
    [HttpPatch("auth/password")]
    public Task ChangePassword([FromBody] ChangePasswordCommand command) => Sender.Send(command);
    
    /// <summary>
    /// Send code to email for resetting the password
    /// </summary>
    /// <param name="command">Email to send code to</param>
    [HttpPost("auth/password-reset-code/email/send")]
    [AllowAnonymous]
    public Task SendPasswordResetCodeToEmail([FromBody] SendPasswordResetCodeToEmailCommand command) => Sender.Send(command);
    
    /// <summary>
    /// Send code to phone number for resetting the password
    /// </summary>
    /// <param name="command">Phone Number to send code to</param>
    [HttpPost("auth/password-reset-code/phone-number/send")]
    [AllowAnonymous]
    public Task SendPasswordResetCodeToPhoneNumber([FromBody] SendPasswordResetCodeToPhoneNumberCommand command) => Sender.Send(command);
    
    /// <summary>
    /// Reset the password by email
    /// </summary>
    /// <param name="command">Data for resetting a password</param>
    [HttpPatch("auth/reset-password/email")]
    [AllowAnonymous]
    public Task ResetPasswordByEmail([FromBody] ResetPasswordByEmailCommand command) => Sender.Send(command);
    
    /// <summary>
    /// Reset the password by phone number
    /// </summary>
    /// <param name="command">Data for resetting a password</param>
    [HttpPatch("auth/reset-password/phone-number")]
    [AllowAnonymous]
    public Task ResetPasswordByPhoneNumber([FromBody] ResetPasswordByPhoneNumberCommand command) => Sender.Send(command);

    /// <summary>
    /// Get external auth services linked to the current user
    /// </summary>
    /// <returns>Linked external auth services</returns>
    [HttpGet("auth/external-services")]
    public Task<IEnumerable<GetExternalAuthServiceResponse>> GetExternalAuthServices() => Sender.Send(new GetExternalAuthServicesQuery());

    /// <summary>
    /// Link an external auth service to the current user
    /// </summary>
    /// <param name="command">External auth service data</param>
    [HttpPost("auth/external-services")]
    public Task LinkExternalAuthService([FromBody] LinkExternalAuthServiceCommand command) => Sender.Send(command);

    /// <summary>
    /// Unlink an external auth service from the current user
    /// </summary>
    /// <param name="command">External auth service to unlink</param>
    [HttpDelete("auth/external-service")]
    public Task UnlinkExternalAuthService([FromBody] UnlinkExternalAuthServiceCommand command) => Sender.Send(command);
}