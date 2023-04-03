using MediatR;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.SendPhoneNumberConfirmationCode;

public class SendPhoneNumberConfirmationCodeCommand : IRequest
{
    public string PhoneNumber { get; set; } = string.Empty;
}