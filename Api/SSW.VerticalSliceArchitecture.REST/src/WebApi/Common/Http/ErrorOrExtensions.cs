namespace SSW.VerticalSliceArchitecture.Common.Http;

public static class ErrorOrExtensions
{
    /// <summary>
    /// Turns a domain error into an RFC 9457 problem response with the matching status code.
    /// </summary>
    /// <remarks>
    /// The domain returns <c>ErrorOr</c> and never throws for a business rule; the translation to
    /// HTTP happens here, at the edge. <c>NotFound</c> becomes 404 and <c>Conflict</c> 409. The
    /// error's code travels in the <c>code</c> extension so a client can branch on it without
    /// parsing the message.
    /// <para>
    /// Only the first error is used: the domain's operations stop at the first broken rule anyway.
    /// An unmapped error type throws instead of falling back to 500 silently, so a missing mapping
    /// is loud.
    /// </para>
    /// </remarks>
    public static ProblemHttpResult ToProblem(this Error error)
    {
        var statusCode = error.Type switch
        {
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => throw new NotSupportedException(
                $"No HTTP status is mapped for {nameof(ErrorType)}.{error.Type} (error code '{error.Code}').")
        };

        return TypedResults.Problem(
            statusCode: statusCode,
            title: error.Description,
            extensions: new Dictionary<string, object?> { ["code"] = error.Code });
    }

    /// <inheritdoc cref="ToProblem(Error)"/>
    public static ProblemHttpResult ToProblem(this IErrorOr result)
    {
        ThrowIfNull(result);

        if (!result.IsError || result.Errors is not { Count: > 0 } errors)
            throw new InvalidOperationException("A successful result has no problem to report.");

        return errors[0].ToProblem();
    }
}
