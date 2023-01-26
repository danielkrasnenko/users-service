using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;
using UsersService.Core.Exceptions.Base;
using UsersService.Core.Resources.Common.Exceptions;

namespace UsersService.Core.Exceptions.Web;

/// <summary>
/// An Exception for being thrown from a middleware with 400 status code
/// </summary>
public class BadRequestException : BaseException
{
    public BadRequestException() : base(ExceptionResources.BadRequestExceptionMessage)
    {
        Failures = new Dictionary<string, string[]>();
    }

    public BadRequestException(string message) : base(message)
    {
        Failures = new Dictionary<string, string[]>();
    }

    public BadRequestException(IEnumerable<ValidationFailure> validationFailures) : this()
    {
        var groupedFailures = validationFailures.GroupBy(vf => vf.PropertyName, vf => vf.ErrorMessage);
        
        foreach (var failure in groupedFailures)
        {
            var propertyName = failure.Key;
            var propertyFailures = failure.ToArray();

            Failures.Add(propertyName, propertyFailures);
        }
    }

    public BadRequestException(IdentityResult identityResult) : this()
    {
        Failures = identityResult.Errors
            .GroupBy(ir => ir.Code)
            .ToDictionary(g => g.Key, g => g.Select(ie => ie.Description).ToArray());
    }

    public BadRequestException(params string[] errors) : this()
    {
        Failures.Add(string.Empty, errors);
    }

    public IDictionary<string, string[]> Failures { get; }

    public bool ShowErrorCodes { get; set; }
}