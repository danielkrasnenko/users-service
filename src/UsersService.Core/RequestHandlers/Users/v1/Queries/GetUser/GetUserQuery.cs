using MediatR;
using UsersService.Core.RequestHandlers.Users.v1.Common.Dtos;

namespace UsersService.Core.RequestHandlers.Users.v1.Queries.GetUser;

public class GetUserQuery : IRequest<UserDto>
{
}