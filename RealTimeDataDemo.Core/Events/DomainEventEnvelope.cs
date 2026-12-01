namespace RealTimeDataDemo.Core.Events;

public sealed record DomainEventEnvelope(
    long Id,
    OrderDomainEvent Event);
