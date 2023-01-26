using UsersService.Core.Exceptions.Base;
using UsersService.Core.Resources.Common.Exceptions;

namespace UsersService.Core.Exceptions.Web;

/// <summary>
/// An Exception for being thrown from a middleware with 404 status code
/// </summary>
public class NotFoundException : BaseException
{
    public NotFoundException() : base(ExceptionResources.NotFoundExceptionMessage)
    {
        Errors = new Dictionary<string, string[]>();
    }

    public NotFoundException(params string[] errors) : this()
    {
        Errors.Add(string.Empty, errors);
    }

    public IDictionary<string, string[]> Errors { get; }
}