using SharedKernel.Exceptions.Base;

namespace UsersService.Core.Exceptions.Web;

/// <summary>
/// An Exception which gets thrown by <see cref="UsersService.Core.Services.HttpService"/>
/// </summary>
public class HttpException : BaseException
{
    public HttpException()
    {
    }

    public HttpException(string message) : base(message)
    {
    }
}