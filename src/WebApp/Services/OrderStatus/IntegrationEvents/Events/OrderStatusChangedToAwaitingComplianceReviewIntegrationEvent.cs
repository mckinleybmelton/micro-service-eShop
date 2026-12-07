using eShop.EventBus.Events;

namespace eShop.WebApp.Services.OrderStatus.IntegrationEvents;

/// <summary>
/// Consumer-side contract for Ordering's <c>OrderStatusChangedToAwaitingComplianceReview</c>
/// integration event (see PR #2 / PARTS-5).
/// </summary>
public record OrderStatusChangedToAwaitingComplianceReviewIntegrationEvent : IntegrationEvent
{
    public int OrderId { get; }
    public string OrderStatus { get; }
    public string BuyerName { get; }
    public string BuyerIdentityGuid { get; }

    public OrderStatusChangedToAwaitingComplianceReviewIntegrationEvent(
        int orderId, string orderStatus, string buyerName, string buyerIdentityGuid)
    {
        OrderId = orderId;
        OrderStatus = orderStatus;
        BuyerName = buyerName;
        BuyerIdentityGuid = buyerIdentityGuid;
    }
}
