namespace UsersService.Core.Exceptions.Base;

/// <summary>
/// An Exception which gets thrown by <see cref="UsersService.Core.Common.Services.HttpService"/>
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