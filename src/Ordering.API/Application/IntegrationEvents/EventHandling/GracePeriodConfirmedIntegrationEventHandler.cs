namespace eShop.Ordering.API.Application.IntegrationEvents.EventHandling;

public class GracePeriodConfirmedIntegrationEventHandler(
    IMediator mediator,
    ILogger<GracePeriodConfirmedIntegrationEventHandler> logger) : IIntegrationEventHandler<GracePeriodConfirmedIntegrationEvent>
{
    /// <summary>
    /// Event handler which confirms that the grace period
    /// has been completed and order will not initially be cancelled.
    /// Therefore, the order process continues for validation or compliance hold.
    /// </summary>
    public async Task Handle(GracePeriodConfirmedIntegrationEvent @event)
    {
        OrderingApiTrace.LogGracePeriodConfirmedForOrder(logger, @event.OrderId, @event.Id);

        var command = new SetAwaitingValidationOrderStatusCommand(@event.OrderId);

        logger.LogInformation(
            "Sending command: {CommandName} - OrderId: {OrderId}",
            command.GetGenericTypeName(),
            command.OrderNumber);

        await mediator.Send(command);
    }
}
