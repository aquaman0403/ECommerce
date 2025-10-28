using ECommerce.Domain.Common;
using FluentValidation.Results;

namespace ECommerce.Application.Common.Exceptions;

public class ValidationException : Exception 
{
    public string ErrorCode { get; } = ErrorCodes.ValidationError;
    public IDictionary<string, string[]> Errors { get; }

    public ValidationException() : base("One or more validation failures have occurred.")
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(IEnumerable<ValidationFailure> failures) : this()
    {
        Errors = failures
            .GroupBy(e => e.PropertyName, e => e.ErrorMessage)
            .ToDictionary(failureGroup => failureGroup.Key, failureGroup => failureGroup.ToArray());
    }

    public ValidationException(IEnumerable<string> errors) : this()
    {
        Errors.Add("GeneralErrors", errors.ToArray());
    }
}