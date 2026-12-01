using Microsoft.AspNetCore.SignalR;
using RealTimeDataDemo.Core.Models;
using RealTimeDataDemo.Core.Services;

namespace RealTimeDataDemo.SignalR.Hubs;

public sealed class OrderHub(OrderCreationService orderCreation, ServerMetricsService metrics) : Hub
{
    public const string Route = "/hubs/orders";

    public const string OrderCreated = "OrderCreated";
    public const string OrderStatusChanged = "OrderStatusChanged";
    public const string StatisticsUpdated = "StatisticsUpdated";

    public override Task OnConnectedAsync()
    {
        metrics.ConnectionOpened();
        return base.OnConnectedAsync();
    }

    public override Task OnDisconnectedAsync(Exception? exception)
    {
        metrics.ConnectionClosed();
        return base.OnDisconnectedAsync(exception);
    }

    public OrderModel AddOrder(string city, decimal amount)
    {
        try
        {
            return orderCreation.Create(city, amount).ToModel();
        }
        catch (ArgumentException ex)
        {
            throw new HubException(ex.Message);
        }
    }
}
