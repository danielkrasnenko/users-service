using MediatR;
using UsersService.Core.RequestHandlers.Users.v1.Common.Responses;

namespace UsersService.Core.RequestHandlers.Users.v1.Queries.GetExternalAuthServices;

public class GetExternalAuthServicesQuery : IRequest<IEnumerable<GetExternalAuthServiceResponse>>
{
}