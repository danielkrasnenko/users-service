using MediatR;
using SharedKernel.Utils.Extensions;
using UsersService.Core.Helpers;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.LoginUserByPhoneNumber;

public class LoginUserByPhoneNumberCommand : IRequest<AuthenticationDataResponse>
{
    private string _phoneNumber = string.Empty;
    public string PhoneNumber
    {
        get => _phoneNumber;
        set => _phoneNumber = value.FormatPhoneNumberForDb();
    }

    public string Password { get; set; } = string.Empty;

    public Guid? DeviceId { get; set; }

    public string DeviceName { get; set; } = null!;

    public string LocationName { get; set; } = null!;

    public JsonIpAddressInput IpAddress { get; set; } = null!;
}