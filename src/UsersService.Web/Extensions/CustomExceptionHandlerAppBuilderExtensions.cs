using SharedKernel.Middlewares;
using UsersService.Web.Middlewares;

namespace UsersService.Web.Extensions;

/// <summary>
/// Custom exception handler extenstion method for <see cref="WebApplication"/>
/// </summary>
public static class CustomExceptionHandlerAppBuilderExtensions
{
    public static void UseCustomExceptionHandler(this WebApplication applicationBuilder)
    {
        if (applicationBuilder.Environment.IsProduction())
        {
            applicationBuilder.UseMiddleware<ProductionCustomExceptionHandlerMiddleware>();
        }
        else
        {
            applicationBuilder.UseMiddleware<CustomExceptionHandlerMiddleware>();
        }
    }
}