using FluentValidation.Results;

namespace Application.Common.Exceptions;

/// <summary>
/// Thrown by <c>RequestValidationBehavior</c> when one or more FluentValidation
/// rules fail. Translated into a 400 response by the API exception handler.
/// </summary>
public class ValidationException : Exception
{
    public ValidationException()
        : base("One or more validation failures have occurred.")
        => Errors = new Dictionary<string, string[]>();

    public ValidationException(IEnumerable<ValidationFailure> failures)
        : this()
    {
        Errors = failures
            .GroupBy(e => e.PropertyName, e => e.ErrorMessage)
            .ToDictionary(g => g.Key, g => g.ToArray());
    }

    public IDictionary<string, string[]> Errors { get; }
}
