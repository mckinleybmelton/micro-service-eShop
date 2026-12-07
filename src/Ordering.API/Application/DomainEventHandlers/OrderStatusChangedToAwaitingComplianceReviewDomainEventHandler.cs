namespace eShop.Ordering.API.Application.DomainEventHandlers;

public class OrderStatusChangedToAwaitingComplianceReviewDomainEventHandler
    : INotificationHandler<OrderStatusChangedToAwaitingComplianceReviewDomainEvent>
{
    private readonly IOrderRepository _orderRepository;
    private readonly ILogger _logger;
    private readonly IBuyerRepository _buyerRepository;
    private readonly IOrderingIntegrationEventService _orderingIntegrationEventService;

    public OrderStatusChangedToAwaitingComplianceReviewDomainEventHandler(
        IOrderRepository orderRepository,
        ILogger<OrderStatusChangedToAwaitingComplianceReviewDomainEventHandler> logger,
        IBuyerRepository buyerRepository,
        IOrderingIntegrationEventService orderingIntegrationEventService)
    {
        _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _buyerRepository = buyerRepository ?? throw new ArgumentNullException(nameof(buyerRepository));
        _orderingIntegrationEventService = orderingIntegrationEventService
            ?? throw new ArgumentNullException(nameof(orderingIntegrationEventService));
    }

    public async Task Handle(OrderStatusChangedToAwaitingComplianceReviewDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        OrderingApiTrace.LogOrderStatusUpdated(_logger, domainEvent.OrderId, OrderStatus.AwaitingComplianceReview);

        var order = await _orderRepository.GetAsync(domainEvent.OrderId);
        var buyer = await _buyerRepository.FindByIdAsync(order.BuyerId.Value);

        // BuyerName is carried for downstream consumers but must never appear in logs (§8).
        var integrationEvent = new OrderStatusChangedToAwaitingComplianceReviewIntegrationEvent(
            order.Id, order.OrderStatus, buyer.Name, buyer.IdentityGuid);

        OrderingApiTrace.LogOrderComplianceIntegrationEventEnqueued(
            _logger,
            integrationEvent.GetType().Name,
            order.Id,
            integrationEvent.Id);

        await _orderingIntegrationEventService.AddAndSaveEventAsync(integrationEvent);
    }
}
