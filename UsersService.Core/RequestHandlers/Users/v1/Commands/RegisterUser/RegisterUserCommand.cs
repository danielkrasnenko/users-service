using MediatR;
using SharedKernel.Enums;
using UsersService.Core.Helpers;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;
using UsersService.Domain.Enums;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.RegisterUser;

public class RegisterUserCommand : IRequest<AuthenticationDataResponse>
{
    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public Language Language { get; set; }

    public string PhoneNumberConfirmationCode { get; set; } = string.Empty;
    
    public string? Password { get; set; }

    public string? ConfirmPassword { get; set; }

    public ExternalAuthService? ExternalAuthService { get; set; }

    public string? AuthorizationCode { get; set; }

    public Guid? InviterId { get; set; }

    public Guid? DeviceId { get; set; }

    public string DeviceName { get; set; } = null!;

    public string LocationName { get; set; } = null!;

    public JsonIpAddressInput IpAddress { get; set; } = null!;
}