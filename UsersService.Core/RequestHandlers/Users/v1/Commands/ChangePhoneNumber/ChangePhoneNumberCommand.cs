using MediatR;
using SharedKernel.Utils.Extensions;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.ChangePhoneNumber;

public class ChangePhoneNumberCommand : IRequest
{
    private string _newPhoneNumber = string.Empty;
    public string NewPhoneNumber
    {
        get => _newPhoneNumber;
        set => _newPhoneNumber = value.FormatPhoneNumberForDb();
    }
    
    public string ConfirmationCode { get; set; } = string.Empty;
}