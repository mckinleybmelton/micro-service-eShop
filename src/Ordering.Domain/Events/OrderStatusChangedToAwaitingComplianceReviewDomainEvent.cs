namespace eShop.Ordering.Domain.Events;

/// <summary>
/// Event used when an order is held for export compliance review.
/// </summary>
public class OrderStatusChangedToAwaitingComplianceReviewDomainEvent : INotification
{
    public int OrderId { get; }

    public OrderStatusChangedToAwaitingComplianceReviewDomainEvent(int orderId)
    {
        OrderId = orderId;
    }
}
