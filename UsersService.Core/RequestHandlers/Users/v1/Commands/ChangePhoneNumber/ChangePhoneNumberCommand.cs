using MediatR;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ChangePhoneNumber;

public class ChangePhoneNumberCommand : IRequest
{
    public string NewPhoneNumber { get; set; } = string.Empty;
    
    public string ConfirmationCode { get; set; } = string.Empty;
}