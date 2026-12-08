using SSW.VerticalSliceArchitecture.Common.Events;
using SSW.VerticalSliceArchitecture.Domain.Heroes;

namespace SSW.VerticalSliceArchitecture.Features.Heroes.PowerLevelUpdated;

/// <summary>
/// Turns the domain event into a server-sent event for the clients listening on
/// <c>GET /api/heroes/power-level-updates</c>.
/// </summary>
/// <remarks>
/// A second handler for the same event, next to the one in the Teams feature that recalculates the
/// team total. Each slice reacts on its own, and neither knows the other exists.
/// </remarks>
public sealed class PowerLevelUpdatedPublisher(HeroPowerLevelUpdates updates)
    : IDomainEventHandler<PowerLevelUpdatedEvent>
{
    public Task HandleAsync(PowerLevelUpdatedEvent domainEvent, CancellationToken cancellationToken)
    {
        ThrowIfNull(domainEvent);

        updates.Publish(HeroResponse.FromDomain(domainEvent.Hero));

        return Task.CompletedTask;
    }
}
