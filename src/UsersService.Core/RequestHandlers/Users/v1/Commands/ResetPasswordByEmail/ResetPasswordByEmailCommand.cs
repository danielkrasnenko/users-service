using MediatR;
using SharedKernel.Utils.Extensions;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ResetPasswordByEmail;

public class ResetPasswordByEmailCommand : IRequest<AuthenticationDataResponse>
{
    private string _email = string.Empty;
    public string Email
    {
        get => _email;
        set => _email = value.NormalizeEmail();
    }

    public string ConfirmationCode { get; set; } = string.Empty;

    public string NewPassword { get; set; } = string.Empty;

    public string ConfirmNewPassword { get; set; } = string.Empty;

    public Guid? DeviceId { get; set; }

    public string DeviceName { get; set; } = null!;
}