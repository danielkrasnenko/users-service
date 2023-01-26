using UsersService.Core.Exceptions.Base;
using UsersService.Core.Resources.Common.Exceptions;

namespace UsersService.Core.Exceptions.Web;

/// <summary>
/// An Exception for being thrown from a middleware with 403 status code
/// </summary>
public class ForbiddenException : BaseException
{
    public ForbiddenException() : base(ExceptionResources.ForbiddenExceptionMessage)
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ForbiddenException(params string[] errors) : this()
    {
        Errors.Add(string.Empty, errors);
    }
    
    public IDictionary<string, string[]> Errors { get; }
}