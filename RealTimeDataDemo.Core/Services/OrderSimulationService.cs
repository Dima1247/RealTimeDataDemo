using Microsoft.Extensions.Hosting;
using RealTimeDataDemo.Core.Entities;
using RealTimeDataDemo.Core.Events;

namespace RealTimeDataDemo.Core.Services;

public sealed class OrderSimulationService(
    OrderCreationService orderCreation,
    OrderStorageService ordersStorage,
    DomainEventStream stream) : BackgroundService
{
    private static readonly TimeSpan CreateInterval = TimeSpan.FromSeconds(20);
    private static readonly TimeSpan ConfirmDelay = TimeSpan.FromSeconds(10);
    private static readonly TimeSpan DeliverDelay = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan FinishDelay = TimeSpan.FromSeconds(10);
    private static readonly string[] Cities = ["Kyiv", "Lviv", "Odesa", "Kharkiv", "Dnipro"];

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var nextCreateAt = DateTimeOffset.UtcNow;
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            var now = DateTimeOffset.UtcNow;

            if (now >= nextCreateAt)
            {
                var city = Cities[Random.Shared.Next(Cities.Length)];
                var amount = Math.Round((decimal)(Random.Shared.NextDouble() * 490 + 10), 2);

                orderCreation.Create(city, amount);
                nextCreateAt = now + CreateInterval;
            }

            foreach (var order in ordersStorage.GetInFlight())
            {
                var delay = GetDelay(order.Status);
                if (now >= order.UpdatedAt + delay)
                {
                    Advance(order, now);
                }
            }
        }
    }

    private static TimeSpan GetDelay(OrderStatus status) => status switch
    {
        OrderStatus.Accepted => ConfirmDelay,
        OrderStatus.Confirmed => DeliverDelay,
        OrderStatus.Delivered => FinishDelay,
        _ => TimeSpan.Zero
    };

    private void Advance(Order order, DateTimeOffset now)
    {
        var previous = order.Status;

        switch (previous)
        {
            case OrderStatus.Accepted:
                if (Random.Shared.NextDouble() < 0.8)
                {
                    order.Confirm();
                }
                else
                {
                    order.Reject("Out of stock");
                }

                break;
            case OrderStatus.Confirmed:
                order.Deliver();
                break;
            case OrderStatus.Delivered:
                if (Random.Shared.NextDouble() < 0.8)
                {
                    order.Complete();
                }
                else
                {
                    order.Fail("Customer did not accept the delivery");
                }

                break;
        }

        stream.Append(new OrderStatusChangedEvent(now, order.ToModel(), previous, order.Status));
    }
}
