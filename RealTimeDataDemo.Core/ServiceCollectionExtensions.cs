using Microsoft.Extensions.DependencyInjection;
using RealTimeDataDemo.Core.Events;
using RealTimeDataDemo.Core.Services;

namespace RealTimeDataDemo.Core;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCore(
        this IServiceCollection services)
    {
        services.AddSingleton(new DomainEventStream(capacity: 2000));
        services.AddSingleton<ServerMetricsService>();
        services.AddSingleton<OrderStorageService>();
        services.AddSingleton<OrderCreationService>();
        services.AddSingleton<BurstService>();
        services.AddHostedService(sp => sp.GetRequiredService<BurstService>());
        services.AddHostedService<OrderSimulationService>();
        services.AddHostedService<OrderStatisticsService>();

        return services;
    }
}
