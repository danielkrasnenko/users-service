using System.Text.Json.Serialization;
using MediatR;
using SharedKernel.Enums;
using SharedKernel.Utils.Extensions;
using UsersService.Core.Helpers;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;
using UsersService.Domain.Enums;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.RegisterUser;

public class RegisterUserCommand : IRequest<AuthenticationDataResponse>
{
    /// <summary>
    /// Full name
    /// </summary>
    /// <remarks>Max length is 80 characters</remarks>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// User email
    /// </summary>
    /// <remarks>
    /// Will be confirmed later.
    /// Can be duplicated until it's not confirmed.
    /// Max length is 255 characters
    /// </remarks>
    private string _email = string.Empty;
    public string Email
    {
        get => _email;
        set => _email = value.NormalizeForDb(false);
    }

    /// <summary>
    /// Phone number
    /// </summary>
    /// <remarks>
    /// Consists of "+" followed by 7 - 15 digits.
    /// Has to be confirmed upon registration.
    /// Has to be unique.
    /// </remarks>
    /// <example>+14156665555</example>
    private string _phoneNumber = string.Empty;
    public string PhoneNumber
    {
        get => _phoneNumber;
        set => _phoneNumber = value.FormatPhoneNumberForDb();
    }

    /// <summary>
    /// Language of the app
    /// </summary>
    public Language Language { get; set; }

    /// <summary>
    /// 6 digit code
    /// </summary>
    public string PhoneNumberConfirmationCode { get; set; } = string.Empty;

    /// <summary>
    /// Strong password
    /// </summary>
    ///<remarks>5-64 characters. Has at least one uppercase letter, one lowercase letters and one digit</remarks>
    public string? Password { get; set; }

    /// <summary>
    /// Password confirmation
    /// </summary>
    /// <remarks>Has to match the original password</remarks>
    public string? ConfirmPassword { get; set; }

    /// <summary>
    /// External authentication service via which to be authenticated in the app
    /// </summary>
    public ExternalAuthService? ExternalAuthService { get; set; }

    /// <summary>
    /// Code received from the external authentication service 
    /// </summary>
    public string? AuthorizationCode { get; set; }

    /// <summary>
    /// Another user ID who invited current one
    /// </summary>
    /// <remarks>Extracted from the URL during registration</remarks>
    public Guid? InviterId { get; set; }

    /// <summary>
    /// ID of the device a user uses
    /// </summary>
    /// <remarks>It can be generated only by the backend</remarks>
    public Guid? DeviceId { get; set; }

    /// <summary>
    /// Name of a user device
    /// </summary>
    /// <remarks>Max length is 255 characters</remarks>
    public string DeviceName { get; set; } = null!;

    /// <summary>
    /// Name of the user location
    /// </summary>
    /// <remarks>Max length is 255 characters</remarks>
    public string LocationName { get; set; } = null!;

    /// <summary>
    /// Current IP address of the user
    /// </summary>
    public JsonIpAddressInput IpAddress { get; set; } = null!;

    [JsonInclude]
    public DateTime LastLoggedInAt { get; set; }

    [JsonInclude]
    public DateTime RegisteredAt { get; set; }
}