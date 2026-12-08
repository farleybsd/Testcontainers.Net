using SSW.VerticalSliceArchitecture.Common.Interfaces;

namespace SSW.VerticalSliceArchitecture.Features.Heroes.PowerLevelUpdated;

public sealed class PowerLevelUpdatedEndpoint : IEndpoint
{
    public const string EventType = "heroPowerLevelUpdated";

    public static void MapEndpoint(IEndpointRouteBuilder app) =>
        HeroesFeature.Group(app)
            .MapGet("/power-level-updates", Handle)
            .WithName("HeroPowerLevelUpdates")
            .WithSummary("Streams a hero each time their power level changes (server-sent events).")
            .WithDescription(
                $"A text/event-stream that stays open. Each message has the event type '{EventType}' " +
                "and a hero as its data. Swagger UI cannot display a stream; use curl -N or an EventSource.");

    /// <remarks>
    /// The stream ends when the client disconnects: <c>RequestAborted</c> cancels the enumeration,
    /// and the subscriber's channel is removed.
    /// </remarks>
    public static ServerSentEventsResult<HeroResponse> Handle(
        HeroPowerLevelUpdates updates,
        HttpContext httpContext)
    {
        ThrowIfNull(httpContext);
        ThrowIfNull(updates);

        return TypedResults.ServerSentEvents(updates.SubscribeAsync(httpContext.RequestAborted), EventType);
    }
}
