using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Threading.Channels;

namespace SSW.VerticalSliceArchitecture.Features.Heroes.PowerLevelUpdated;

/// <summary>
/// An in-process broadcast of heroes whose power level changed: the REST counterpart of the GraphQL
/// subscription topic.
/// </summary>
/// <remarks>
/// Each subscriber gets its own bounded channel, so a slow client drops its oldest messages instead
/// of holding up the publisher or the other clients.
/// <para>
/// TODO: in-memory keeps the stream to one process. Swap it for Redis or Azure Service Bus before
/// running more than one instance.
/// </para>
/// </remarks>
public sealed class HeroPowerLevelUpdates
{
    private const int BufferPerSubscriber = 100;

    private readonly ConcurrentDictionary<Guid, Channel<HeroResponse>> _subscribers = new();

    public void Publish(HeroResponse hero)
    {
        foreach (var subscriber in _subscribers.Values)
            subscriber.Writer.TryWrite(hero);
    }

    /// <summary>Every hero published from now until <paramref name="cancellationToken"/> fires.</summary>
    public async IAsyncEnumerable<HeroResponse> SubscribeAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var id = Guid.NewGuid();
        var channel = Channel.CreateBounded<HeroResponse>(new BoundedChannelOptions(BufferPerSubscriber)
        {
            FullMode = BoundedChannelFullMode.DropOldest,
            SingleReader = true
        });

        _subscribers[id] = channel;

        try
        {
            await foreach (var hero in channel.Reader.ReadAllAsync(cancellationToken))
                yield return hero;
        }
        finally
        {
            _subscribers.TryRemove(id, out _);
        }
    }
}
