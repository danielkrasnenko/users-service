using MediatR;
using SharedKernel.Utils.Extensions;
using UsersService.Core.Helpers;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.LoginUserByEmail;

public class LoginUserByEmailCommand : IRequest<AuthenticationDataResponse>
{
    private string _email = string.Empty;
    public string Email
    {
        get => _email;
        set => _email = value.NormalizeForDb(false);
    }
    
    public string Password { get; set; } = string.Empty;

    public Guid? DeviceId { get; set; }

    public string DeviceName { get; set; } = null!;

    public string LocationName { get; set; } = null!;

    public JsonIpAddressInput IpAddress { get; set; } = null!;
}