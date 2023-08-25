using MediatR;
using SharedKernel.Utils.Extensions;

namespace UsersService.Core.RequestHandlers.Users.v1.Queries.CheckPhoneNumber;

public class CheckPhoneNumberQuery : IRequest<CheckPhoneNumberResponse>
{
    private string _phoneNumber = string.Empty;
    public string PhoneNumber
    {
        get => _phoneNumber;
        set => _phoneNumber = value.FormatPhoneNumberForDb();
    }
}