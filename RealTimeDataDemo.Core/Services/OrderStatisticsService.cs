using Microsoft.Extensions.Hosting;
using RealTimeDataDemo.Core.Entities;
using RealTimeDataDemo.Core.Events;
using RealTimeDataDemo.Core.Models;

namespace RealTimeDataDemo.Core.Services;

public sealed class OrderStatisticsService(
    OrderStorageService ordersStorage,
    DomainEventStream stream) : BackgroundService
{
    private static readonly TimeSpan PublishInterval = TimeSpan.FromSeconds(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(PublishInterval);

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            stream.Append(new StatisticsUpdatedEvent(DateTimeOffset.UtcNow, Calculate()));
        }
    }

    private OrderStatisticsModel Calculate()
    {
        var orders = ordersStorage.GetAll();

        var countByStatus = Enum.GetValues<OrderStatus>()
            .Where(status => status != OrderStatus.None)
            .ToDictionary(status => status, status => orders.Count(o => o.Status == status));

        var totalAmount = orders
            .Where(o => o.Status == OrderStatus.Completed)
            .Sum(o => o.Amount);

        return new OrderStatisticsModel
        {
            TotalOrders = orders.Count,
            CountByStatus = countByStatus,
            TotalAmount = totalAmount
        };
    }
}
