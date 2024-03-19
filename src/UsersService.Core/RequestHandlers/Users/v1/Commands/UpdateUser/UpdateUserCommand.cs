using MediatR;
using SharedKernel.Enums;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.UpdateUser;

public class UpdateUserCommand : IRequest
{
    public string Name { get; set; } = string.Empty;

    public AppLanguage AppLanguage { get; set; }
}