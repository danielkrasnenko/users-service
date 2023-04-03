using MediatR;

namespace UsersService.Core.RequestHandlers.Users.v1.Queries.CheckPhoneNumber;

public class CheckPhoneNumberQuery : IRequest<CheckPhoneNumberResponse>
{
    public string PhoneNumber { get; set; } = string.Empty;
}