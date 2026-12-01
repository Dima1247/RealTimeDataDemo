using Microsoft.Extensions.Hosting;
using RealTimeDataDemo.Core.Entities;
using RealTimeDataDemo.Core.Events;

namespace RealTimeDataDemo.Core.Services;

public sealed class BurstService(DomainEventStream stream) : BackgroundService
{
    private const int TicksPerSecond = 10;
    private const int MaxRate = 2000;

    private int _rate;

    public int Rate => Volatile.Read(ref _rate);

    public void SetRate(int eventsPerSecond)
    {
        Volatile.Write(ref _rate, Math.Clamp(eventsPerSecond, 0, MaxRate));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1d / TicksPerSecond));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            for (var i = 0; i < Rate / TicksPerSecond; i++)
            {
                var order = Order.Create(Guid.CreateVersion7(), "Burst", 10m);
                stream.Append(new OrderCreatedEvent(DateTimeOffset.UtcNow, order.ToModel()));
            }
        }
    }
}
