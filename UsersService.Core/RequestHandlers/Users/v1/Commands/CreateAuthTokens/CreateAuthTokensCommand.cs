using System.Net;
using MediatR;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.CreateAuthTokens;

public class CreateAuthTokensCommand : IRequest<AuthenticationDataResponse>
{
    public Guid UserId { get; set; }

    public Guid? DeviceId { get; set; }

    public string DeviceName { get; set; } = null!;

    public string LocationName { get; set; } = null!;

    public IPAddress IpAddress { get; set; } = null!;

    public string? ExternalAuthServiceError { get; set; }
}