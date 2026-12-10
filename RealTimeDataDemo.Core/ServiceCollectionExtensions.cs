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
        services.AddSingleton<MetricsService>();
        services.AddSingleton<OrderStorageService>();
        services.AddSingleton<OrderSimulationService>()
            .AddHostedService(sp => sp.GetRequiredService<OrderSimulationService>());
        services.AddSingleton<BurstService>()
            .AddHostedService(sp => sp.GetRequiredService<BurstService>());
        services.AddHostedService<OrderStatisticsService>();

        return services;
    }
}
