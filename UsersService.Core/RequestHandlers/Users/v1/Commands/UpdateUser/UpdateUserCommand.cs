using MediatR;
using SharedKernel.Enums;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;

namespace UsersService.Core.RequestHandlers.Users.v1.Commands.UpdateUser;

public class UpdateUserCommand : IRequest<UserDto>
{
    public string Name { get; set; } = string.Empty;

    public Language Language { get; set; }
}