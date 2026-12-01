using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using RealTimeDataDemo.Core.Events;

namespace RealTimeDataDemo.ServerSideEvents.Broadcasters;

public sealed class OrderEventsBroadcaster(DomainEventStream stream) : BackgroundService
{
    private readonly ConcurrentDictionary<Channel<DomainEventEnvelope>, byte> _subscribers = new();

    protected override async Task ExecuteAsync(
        CancellationToken cancellationToken)
    {
        await foreach (var envelope in stream.Subscribe(null, cancellationToken))
        {
            foreach (var ch in _subscribers.Keys)
            {
                ch.Writer.TryWrite(envelope);
            }
        }
    }

    public async IAsyncEnumerable<DomainEventEnvelope> Subscribe(
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var channel = Channel.CreateBounded<DomainEventEnvelope>(new BoundedChannelOptions(2000)
        {
            FullMode = BoundedChannelFullMode.DropOldest
        });

        _subscribers.TryAdd(channel, 0);
        try
        {
            await foreach (var envelope in channel.Reader.ReadAllAsync(cancellationToken))
            {
                yield return envelope;
            }
        }
        finally
        {
            _subscribers.TryRemove(channel, out _);
        }
    }
}