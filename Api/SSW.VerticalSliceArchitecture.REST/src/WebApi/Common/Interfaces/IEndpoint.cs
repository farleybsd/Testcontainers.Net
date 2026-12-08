namespace SSW.VerticalSliceArchitecture.Common.Interfaces;

/// <summary>
/// One HTTP endpoint — one use case. Implemented by the <c>{UseCase}Endpoint</c> class of a slice.
/// </summary>
/// <remarks>
/// Static abstract, so the endpoint class carries no state and is never instantiated: the route
/// handler is a static method, and the services it needs are parameters, resolved per request.
/// </remarks>
public interface IEndpoint
{
    static abstract void MapEndpoint(IEndpointRouteBuilder app);
}
