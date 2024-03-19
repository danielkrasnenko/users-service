using SharedKernel.Exceptions.Web;
using SharedKernel.Utils.UnauthorizedExceptionFactory;
using UsersService.Core.Resources.Exceptions;

namespace UsersService.Infrastructure.Utils.UnauthorizedExceptionFactory;

public class UnauthorizedExceptionFactory : IUnauthorizedExceptionFactory
{
    public UnauthorizedException Create() => new(ExceptionResources.UnauthorizedExceptionMessage);
}