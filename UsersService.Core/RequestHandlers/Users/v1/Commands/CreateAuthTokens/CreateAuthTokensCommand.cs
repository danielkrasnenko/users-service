using MediatR;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.CreateAuthTokens;

public class CreateAuthTokensCommand : IRequest<AuthenticationDataResponse>
{
    public Guid UserId { get; set; }
    
    public Guid? DeviceId { get; set; }

    public string? ExternalAuthServiceError { get; set; }
}