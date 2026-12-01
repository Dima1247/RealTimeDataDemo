using RealTimeDataDemo.Core.Entities;

namespace RealTimeDataDemo.Core.Models;

public sealed class OrderStatisticsModel
{
    public int TotalOrders { get; init; }
    public decimal TotalAmount { get; init; }
    public IReadOnlyDictionary<OrderStatus, int>? CountByStatus { get; init; }
}
