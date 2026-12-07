namespace eShop.Ordering.API.Extensions;

internal static partial class OrderingApiTrace
{
    [LoggerMessage(EventId = 1, EventName = "OrderStatusUpdated", Level = LogLevel.Trace, Message = "Order with Id: {OrderId} has been successfully updated to status {Status}")]
    public static partial void LogOrderStatusUpdated(ILogger logger, int orderId, OrderStatus status);

    [LoggerMessage(EventId = 2, EventName = "PaymentMethodUpdated", Level = LogLevel.Trace, Message = "Order with Id: {OrderId} has been successfully updated with a payment method {PaymentMethod} ({Id})")]
    public static partial void LogOrderPaymentMethodUpdated(ILogger logger, int orderId, string paymentMethod, int id);

    [LoggerMessage(EventId = 3, EventName = "BuyerAndPaymentValidatedOrUpdated", Level = LogLevel.Trace, Message = "Buyer {BuyerId} and related payment method were validated or updated for order Id: {OrderId}.")]
    public static partial void LogOrderBuyerAndPaymentValidatedOrUpdated(ILogger logger, int buyerId, int orderId);

    [LoggerMessage(EventId = 4, EventName = "OrderHeldForComplianceReview", Level = LogLevel.Information, Message = "Order {OrderId} held for compliance review")]
    public static partial void LogOrderHeldForComplianceReview(ILogger logger, int orderId);

    [LoggerMessage(EventId = 7, EventName = "OrderProceedingToStockValidation", Level = LogLevel.Information, Message = "Order {OrderId} proceeding to stock validation")]
    public static partial void LogOrderProceedingToStockValidation(ILogger logger, int orderId);

    [LoggerMessage(EventId = 8, EventName = "GracePeriodConfirmedForOrder", Level = LogLevel.Information, Message = "Grace period confirmed for order {OrderId} (IntegrationEventId: {IntegrationEventId})")]
    public static partial void LogGracePeriodConfirmedForOrder(ILogger logger, int orderId, Guid integrationEventId);

    [LoggerMessage(EventId = 9, EventName = "OrderComplianceIntegrationEventEnqueued", Level = LogLevel.Information, Message = "Enqueued {IntegrationEventType} for order {OrderId} (IntegrationEventId: {IntegrationEventId})")]
    public static partial void LogOrderComplianceIntegrationEventEnqueued(ILogger logger, string integrationEventType, int orderId, Guid integrationEventId);

    [LoggerMessage(EventId = 10, EventName = "IntegrationEventPublishing", Level = LogLevel.Information, Message = "Publishing integration event {IntegrationEventId} ({IntegrationEventType})")]
    public static partial void LogIntegrationEventPublishing(ILogger logger, Guid integrationEventId, string integrationEventType);

    [LoggerMessage(EventId = 11, EventName = "IntegrationEventPublishFailed", Level = LogLevel.Error, Message = "Error publishing integration event {IntegrationEventId} ({IntegrationEventType})")]
    public static partial void LogIntegrationEventPublishFailed(ILogger logger, Exception exception, Guid integrationEventId, string integrationEventType);

    [LoggerMessage(EventId = 12, EventName = "IntegrationEventEnqueued", Level = LogLevel.Information, Message = "Enqueued integration event {IntegrationEventId} ({IntegrationEventType})")]
    public static partial void LogIntegrationEventEnqueued(ILogger logger, Guid integrationEventId, string integrationEventType);
}
