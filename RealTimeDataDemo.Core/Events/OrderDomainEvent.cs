using RealTimeDataDemo.Core.Entities;
using RealTimeDataDemo.Core.Models;

namespace RealTimeDataDemo.Core.Events;

public abstract record OrderDomainEvent(DateTimeOffset OccurredAt);

public sealed record OrderCreatedEvent(
    DateTimeOffset OccurredAt,
    OrderModel Order) : OrderDomainEvent(OccurredAt);

public sealed record OrderStatusChangedEvent(
    DateTimeOffset OccurredAt,
    OrderModel Order,
    OrderStatus PreviousStatus,
    OrderStatus CurrentStatus) : OrderDomainEvent(OccurredAt);

public sealed record StatisticsUpdatedEvent(
    DateTimeOffset OccurredAt,
    OrderStatisticsModel StatisticsModel) : OrderDomainEvent(OccurredAt);