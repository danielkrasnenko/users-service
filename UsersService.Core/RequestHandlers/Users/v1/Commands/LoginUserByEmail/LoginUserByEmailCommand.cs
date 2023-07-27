using MediatR;
using UsersService.Core.Helpers;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.LoginUserByEmail;

public class LoginUserByEmailCommand : IRequest<AuthenticationDataResponse>
{
    public string Email { get; set; } = string.Empty;
    
    public string Password { get; set; } = string.Empty;

    public Guid? DeviceId { get; set; }

    public string DeviceName { get; set; } = null!;

    public string LocationName { get; set; } = null!;

    public JsonIpAddressInput IpAddress { get; set; } = null!;
}