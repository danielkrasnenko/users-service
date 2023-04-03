using MediatR;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.LoginUserByEmail;

public class LoginUserByEmailCommand : IRequest<AuthenticationDataResponse>
{
    public string Email { get; set; } = string.Empty;
    
    public string Password { get; set; } = string.Empty;

    public Guid? DeviceId { get; set; }
}