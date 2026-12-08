using SSW.VerticalSliceArchitecture.Common.Interfaces;

namespace SSW.VerticalSliceArchitecture.Features.Teams;

public sealed class TeamsFeature : IFeature
{
    public const string Route = "/api/teams";
    public const string Tag = "Teams";

    public static void ConfigureServices(IServiceCollection services, IConfiguration config)
    {
        // TODO: Add feature-specific services here
    }

    /// <summary>The route group every team endpoint hangs off, so the prefix and tag live in one place.</summary>
    public static RouteGroupBuilder Group(IEndpointRouteBuilder app) =>
        app.MapGroup(Route).WithTags(Tag);
}
