using eShop.Ordering.API.Application.IntegrationEvents.Events;
using eShop.Ordering.Domain.AggregatesModel.OrderAggregate;

namespace eShop.Ordering.UnitTests.Application;

[TestClass]
public class PlatformLoggingComplianceTests
{
    [TestMethod]
    public void Compliance_integration_event_carries_order_id_for_structured_logging()
    {
        var evt = new OrderStatusChangedToAwaitingComplianceReviewIntegrationEvent(
            orderId: 42,
            orderStatus: OrderStatus.AwaitingComplianceReview,
            buyerName: "must-not-appear-in-logs",
            buyerIdentityGuid: "identity-guid");

        Assert.AreEqual(42, evt.OrderId);
        Assert.AreEqual(OrderStatus.AwaitingComplianceReview, evt.OrderStatus);
        // BuyerName remains on the wire contract for consumers; platform logging must use OrderId only.
        Assert.IsFalse(string.IsNullOrEmpty(evt.BuyerName));
    }

    [TestMethod]
    public void Grace_period_event_exposes_order_id_for_structured_logging()
    {
        var evt = new GracePeriodConfirmedIntegrationEvent(99);

        Assert.AreEqual(99, evt.OrderId);
        Assert.AreNotEqual(Guid.Empty, evt.Id);
    }
}
