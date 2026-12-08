using SSW.VerticalSliceArchitecture.Common.Interfaces;
using SSW.VerticalSliceArchitecture.Features.Heroes.PowerLevelUpdated;

namespace SSW.VerticalSliceArchitecture.Features.Heroes;

public sealed class HeroesFeature : IFeature
{
    public const string Route = "/api/heroes";
    public const string Tag = "Heroes";

    public static void ConfigureServices(IServiceCollection services, IConfiguration config)
    {
        // One stream shared by every subscriber of GET /api/heroes/power-level-updates.
        services.AddSingleton<HeroPowerLevelUpdates>();
    }

    /// <summary>The route group every hero endpoint hangs off, so the prefix and tag live in one place.</summary>
    public static RouteGroupBuilder Group(IEndpointRouteBuilder app) =>
        app.MapGroup(Route).WithTags(Tag);
}
