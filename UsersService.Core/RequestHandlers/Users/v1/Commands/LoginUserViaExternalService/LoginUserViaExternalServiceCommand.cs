using MediatR;
using UsersService.Core.Helpers;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;
using UsersService.Domain.Enums;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.LoginUserViaExternalService;

public class LoginUserViaExternalServiceCommand : IRequest<AuthenticationDataResponse>
{
    public ExternalAuthService ExternalAuthService { get; set; }

    public string AuthorizationCode { get; set; } = string.Empty;

    public Guid? DeviceId { get; set; }

    public string DeviceName { get; set; } = null!;

    public string LocationName { get; set; } = null!;

    public JsonIPAddressInput IpAddress { get; set; } = null!;
}