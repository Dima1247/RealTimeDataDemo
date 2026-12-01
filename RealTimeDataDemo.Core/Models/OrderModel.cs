using RealTimeDataDemo.Core.Entities;

namespace RealTimeDataDemo.Core.Models;

public sealed class OrderModel
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; init; }
    public string? City { get; init; }
    public decimal Amount { get; init; }
    public OrderStatus Status { get; init; }
    public string? RejectionReason { get; init; }
    public string? FailureReason { get; init; }
    public DateTimeOffset? DeliveredAt { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }
}