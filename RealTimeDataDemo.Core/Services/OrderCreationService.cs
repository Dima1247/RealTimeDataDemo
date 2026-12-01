using RealTimeDataDemo.Core.Entities;
using RealTimeDataDemo.Core.Events;

namespace RealTimeDataDemo.Core.Services;

public sealed class OrderCreationService(
    OrderStorageService ordersStorage,
    DomainEventStream stream)
{
    public Order Create(string city, decimal amount)
    {
        var order = Order.Create(Guid.CreateVersion7(), city, amount);

        ordersStorage.Add(order);
        stream.Append(new OrderCreatedEvent(DateTimeOffset.UtcNow, order.ToModel()));

        return order;
    }
}
