using FluentValidation.Results;

namespace SSW.VerticalSliceArchitecture.Common.Http;

public static class ValidationExtensions
{
    /// <summary>
    /// The 400 response for a request that failed validation, in the standard
    /// <c>ValidationProblemDetails</c> shape: one entry per field, each with its messages.
    /// </summary>
    public static ValidationProblem ToValidationProblem(this ValidationResult result)
    {
        ThrowIfNull(result);

        return TypedResults.ValidationProblem(result.ToDictionary(), title: "One or more input fields are invalid.");
    }
}
