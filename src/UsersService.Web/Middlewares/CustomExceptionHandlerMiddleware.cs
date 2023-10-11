using SharedKernel.Exceptions;
using SharedKernel.Exceptions.Base;
using UsersService.Core.Resources.Exceptions;

namespace UsersService.Web.Middlewares;

/// <summary>
/// A middleware for appropriate handling of thrown custom exceptions
/// in the app in the Production environment
/// </summary>
public class ProductionCustomExceptionHandlerMiddleware : CustomExceptionHandlerMiddleware
{
    public ProductionCustomExceptionHandlerMiddleware(RequestDelegate next, ILogger<ProductionCustomExceptionHandlerMiddleware> logger) : base(next, logger)
    {
        BaseExceptionMapper = ex => new BaseException(ExceptionResources.BaseExceptionProductionMessage, ex.Code);
    }
}