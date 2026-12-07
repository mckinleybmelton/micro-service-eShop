using eShop.EventBus.Abstractions;

namespace eShop.WebApp.Services.OrderStatus.IntegrationEvents;

public class OrderStatusChangedToAwaitingComplianceReviewIntegrationEventHandler(
    OrderStatusNotificationService orderStatusNotificationService,
    ILogger<OrderStatusChangedToAwaitingComplianceReviewIntegrationEventHandler> logger)
    : IIntegrationEventHandler<OrderStatusChangedToAwaitingComplianceReviewIntegrationEvent>
{
    public async Task Handle(OrderStatusChangedToAwaitingComplianceReviewIntegrationEvent @event)
    {
        logger.LogInformation(
            "Handling integration event {IntegrationEventId} for order {OrderId}",
            @event.Id,
            @event.OrderId);

        await orderStatusNotificationService.NotifyOrderStatusChangedAsync(@event.BuyerIdentityGuid);
    }
}
