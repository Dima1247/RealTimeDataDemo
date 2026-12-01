using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using RealTimeDataDemo.Core;
using RealTimeDataDemo.Core.Events;
using RealTimeDataDemo.Core.Models;
using RealTimeDataDemo.Core.Services;
using RealTimeDataDemo.ServerSideEvents.Broadcasters;

namespace RealTimeDataDemo.ServerSideEvents.Endpoints;

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    UseStringEnumConverter = true)]
[JsonSerializable(typeof(OrderCreatedEvent))]
[JsonSerializable(typeof(OrderStatusChangedEvent))]
[JsonSerializable(typeof(StatisticsUpdatedEvent))]
[JsonSerializable(typeof(ServerInfoModel))]
internal sealed partial class OrderEventsJsonContext : JsonSerializerContext;

public static class OrderEventsEndpoint
{
    public static void MapOrderEvents(
        this IEndpointRouteBuilder endpoints,
        string pattern = "/sse/events")
    {
        endpoints.MapGet(pattern, (
            HttpContext context,
            OrderEventsBroadcaster broadcaster,
            DomainEventStream stream,
            ServerMetricsService metrics,
            CancellationToken cancellationToken) =>
        {
            long? lastEventId = long.TryParse(context.Request.Headers["Last-Event-ID"], out var id) ? id : null;

            return TypedResults.ServerSentEvents(Stream(broadcaster, stream, metrics, lastEventId, cancellationToken));
        });
    }

    private static async IAsyncEnumerable<SseItem<string>> Stream(
        OrderEventsBroadcaster broadcaster,
        DomainEventStream stream,
        ServerMetricsService metrics,
        long? lastEventId,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        metrics.ConnectionOpened();
        try
        {
            await foreach (var envelope in stream.Subscribe(lastEventId, cancellationToken))
            // await foreach (var envelope in broadcaster.Subscribe(cancellationToken))
            {
                var (type, json) = envelope.Event switch
                {
                    OrderCreatedEvent e => ("order-created",
                        JsonSerializer.Serialize(e, OrderEventsJsonContext.Default.OrderCreatedEvent)),
                    OrderStatusChangedEvent e => ("order-status-changed",
                        JsonSerializer.Serialize(e, OrderEventsJsonContext.Default.OrderStatusChangedEvent)),
                    StatisticsUpdatedEvent e => ("statistics-updated",
                        JsonSerializer.Serialize(e, OrderEventsJsonContext.Default.StatisticsUpdatedEvent)),
                    _ => (null, null)
                };

                if (type is not null)
                {
                    yield return new SseItem<string>(json!, type)
                    {
                        EventId = envelope.Id.ToString()
                    };
                }
            }
        }
        finally
        {
            metrics.ConnectionClosed();
        }
    }
}
