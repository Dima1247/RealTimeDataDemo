using System.Collections.Concurrent;
using RealTimeDataDemo.Core.Entities;

namespace RealTimeDataDemo.Core.Services;

public sealed class OrderStorageService
{
    private readonly ConcurrentDictionary<Guid, Order> _orders = new();

    public void Add(Order order)
    {
        if (!_orders.TryAdd(order.Id, order))
        {
            throw new InvalidOperationException($"Order {order.Id} already exists.");
        }
    }

    public Order? GetOrder(Guid id)
    {
        return _orders.GetValueOrDefault(id);
    }

    public IReadOnlyList<Order> GetAll()
    {
        return _orders.Values
            .OrderBy(o => o.CreatedAt)
            .ToList();
    }

    public IReadOnlyList<Order> GetInFlight()
    {
        return _orders.Values
            .Where(o => o.Status is OrderStatus.Accepted or OrderStatus.Confirmed or OrderStatus.Delivered)
            .OrderBy(o => o.CreatedAt)
            .ToList();
    }
}