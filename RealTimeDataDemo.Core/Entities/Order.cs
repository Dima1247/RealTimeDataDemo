using RealTimeDataDemo.Core.Models;

namespace RealTimeDataDemo.Core.Entities;

public sealed class Order
{
    private Order()
    {
    }

    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public string? City { get; private set; }
    public decimal Amount { get; private set; }
    public OrderStatus Status { get; private set; }
    public string? RejectionReason { get; private set; }
    public string? FailureReason { get; private set; }
    public DateTimeOffset? DeliveredAt { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static Order Create(
        Guid customerId,
        string city,
        decimal amount)
    {
        if (customerId == Guid.Empty)
        {
            throw new ArgumentException("Customer id is required.", nameof(customerId));
        }

        if (string.IsNullOrWhiteSpace(city))
        {
            throw new ArgumentException("City is required.", nameof(city));
        }

        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");
        }

        var now = DateTimeOffset.UtcNow;

        var order = new Order
        {
            Id = Guid.CreateVersion7(),
            CustomerId = customerId,
            City = city,
            Amount = amount,
            Status = OrderStatus.Accepted,
            CreatedAt = now,
            UpdatedAt = now,
        };

        return order;
    }

    public void Confirm()
    {
        if (Status != OrderStatus.Accepted)
        {
            throw new InvalidOperationException($"Order {Id} cannot be confirmed from status {Status}.");
        }

        Status = OrderStatus.Confirmed;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Reject(
        string reason)
    {
        if (Status != OrderStatus.Accepted)
        {
            throw new InvalidOperationException($"Order {Id} cannot be rejected from status {Status}.");
        }

        Status = OrderStatus.Rejected;
        UpdatedAt = DateTimeOffset.UtcNow;
        RejectionReason = reason;
    }

    public void Deliver()
    {
        if (Status != OrderStatus.Confirmed)
        {
            throw new InvalidOperationException($"Order {Id} cannot be delivered from status {Status}.");
        }

        var now = DateTimeOffset.UtcNow;

        Status = OrderStatus.Delivered;
        UpdatedAt = now;
        DeliveredAt = now;
    }

    public void Complete()
    {
        if (Status != OrderStatus.Delivered)
        {
            throw new InvalidOperationException($"Order {Id} cannot be completed from status {Status}.");
        }

        Status = OrderStatus.Completed;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Fail(
        string reason)
    {
        if (Status == OrderStatus.Failed)
        {
            throw new InvalidOperationException($"Order {Id} is already failed.");
        }

        if (Status == OrderStatus.Completed)
        {
            throw new InvalidOperationException($"Order {Id} cannot be failed after Completion.");
        }

        Status = OrderStatus.Failed;
        UpdatedAt = DateTimeOffset.UtcNow;
        FailureReason = reason;
    }

    public OrderModel ToModel() =>
        new OrderModel
        {
            Id = Id,
            CustomerId = CustomerId,
            City = City,
            Amount = Amount,
            Status = Status,
            RejectionReason = RejectionReason,
            FailureReason = FailureReason,
            DeliveredAt = DeliveredAt,
            CreatedAt = CreatedAt,
            UpdatedAt = UpdatedAt
        };
}
