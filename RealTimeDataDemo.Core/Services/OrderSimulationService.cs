using Microsoft.Extensions.Hosting;
using RealTimeDataDemo.Core.Entities;
using RealTimeDataDemo.Core.Events;

namespace RealTimeDataDemo.Core.Services;

public sealed class OrderSimulationService(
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

                Create(city, amount);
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

    public Order Create(string city, decimal amount)
    {
        var order = Order.Create(Guid.CreateVersion7(), city, amount);

        ordersStorage.Add(order);
        stream.Append(new OrderCreatedEvent(DateTimeOffset.UtcNow, order.ToModel()));

        return order;
    }

    private void Advance(Order order, DateTimeOffset now)
    {
        var previous = order.Status;

        switch (previous)
        {
            case OrderStatus.Accepted when Random.Shared.NextDouble() < 0.8:
                order.Confirm();
                break;
            case OrderStatus.Accepted:
                order.Reject("Out of stock");
                break;
            case OrderStatus.Confirmed:
                order.Deliver();
                break;
            case OrderStatus.Delivered when Random.Shared.NextDouble() < 0.8:
                order.Complete();
                break;
            case OrderStatus.Delivered:
                order.Fail("Customer did not accept the delivery");
                break;
        }

        stream.Append(new OrderStatusChangedEvent(now, order.ToModel(), previous, order.Status));
    }

    private static TimeSpan GetDelay(OrderStatus status) => status switch
    {
        OrderStatus.Accepted => ConfirmDelay,
        OrderStatus.Confirmed => DeliverDelay,
        OrderStatus.Delivered => FinishDelay,
        _ => TimeSpan.Zero
    };
}
