using MediatR;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.SendPasswordResetCodeToPhoneNumber;

public class SendPasswordResetCodeToPhoneNumberCommand : IRequest
{
    public string PhoneNumber { get; set; } = string.Empty;
}