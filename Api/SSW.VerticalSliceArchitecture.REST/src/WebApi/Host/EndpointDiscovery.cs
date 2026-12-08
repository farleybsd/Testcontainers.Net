using System.Reflection;
using SSW.VerticalSliceArchitecture.Common.Interfaces;

namespace SSW.VerticalSliceArchitecture.Host;

/// <summary>
/// Maps every <see cref="IEndpoint"/> found in the given assemblies.
/// </summary>
/// <remarks>
/// The REST counterpart of the GraphQL source generator: a slice joins the API by existing, and
/// there is no central route table to edit.
/// </remarks>
public static class EndpointDiscovery
{
    private static readonly Type EndpointType = typeof(IEndpoint);

    public static IEndpointRouteBuilder MapEndpoints(this IEndpointRouteBuilder app, params Assembly[] assemblies)
    {
        if (assemblies.Length == 0)
            throw new ArgumentException("At least one assembly must be provided.", nameof(assemblies));

        var endpointTypes = assemblies
            .SelectMany(a => a.GetTypes())
            .Where(t => EndpointType.IsAssignableFrom(t) && t is { IsInterface: false, IsAbstract: false })
            .OrderBy(t => t.FullName, StringComparer.Ordinal);

        foreach (var type in endpointTypes)
        {
            var method = type.GetMethod(nameof(IEndpoint.MapEndpoint), BindingFlags.Static | BindingFlags.Public)
                         ?? throw new InvalidOperationException($"{type} does not declare {nameof(IEndpoint.MapEndpoint)}.");

            method.Invoke(null, [app]);
        }

        return app;
    }
}
