using Microsoft.AspNetCore.SignalR;
using RealTimeDataDemo.Core.Events;
using RealTimeDataDemo.SignalR.Hubs;

namespace RealTimeDataDemo.SignalR.Broadcasters;

public sealed class OrderEventsBroadcaster(
    DomainEventStream stream,
    IHubContext<OrderHub> hub) : BackgroundService
{
    protected override async Task ExecuteAsync(
        CancellationToken cancellationToken)
    {
        try
        {
            await foreach (var envelope in stream.Subscribe(null, cancellationToken))
            {
                var (method, payload) = envelope.Event switch
                {
                    OrderCreatedEvent e => (OrderHub.OrderCreated, (object)e),
                    OrderStatusChangedEvent e => (OrderHub.OrderStatusChanged, e),
                    StatisticsUpdatedEvent e => (OrderHub.StatisticsUpdated, e),
                    _ => (null, null)
                };

                if (method is not null)
                {
                    await hub.Clients.All.SendAsync(method, payload, cancellationToken);
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Host is shutting down.
        }
    }
}
