namespace eShop.Ordering.API.Application.Commands;

using eShop.Ordering.API.Application.Configuration;
using Microsoft.Extensions.Options;

// Regular CommandHandler
public class SetAwaitingValidationOrderStatusCommandHandler : IRequestHandler<SetAwaitingValidationOrderStatusCommand, bool>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IOptions<OrderingFeatureOptions> _featureOptions;
    private readonly ILogger<SetAwaitingValidationOrderStatusCommandHandler> _logger;

    public SetAwaitingValidationOrderStatusCommandHandler(
        IOrderRepository orderRepository,
        IOptions<OrderingFeatureOptions> featureOptions,
        ILogger<SetAwaitingValidationOrderStatusCommandHandler> logger)
    {
        _orderRepository = orderRepository;
        _featureOptions = featureOptions;
        _logger = logger;
    }

    /// <summary>
    /// Handler which processes the command when
    /// graceperiod has finished. When the compliance-hold feature is enabled
    /// and the order requires review, the order is held instead of stock validation.
    /// </summary>
    public async Task<bool> Handle(SetAwaitingValidationOrderStatusCommand command, CancellationToken cancellationToken)
    {
        var orderToUpdate = await _orderRepository.GetAsync(command.OrderNumber);
        if (orderToUpdate == null)
        {
            return false;
        }

        if (_featureOptions.Value.ComplianceHold && orderToUpdate.RequiresComplianceReview())
        {
            OrderingApiTrace.LogOrderHeldForComplianceReview(_logger, orderToUpdate.Id);
            orderToUpdate.SetAwaitingComplianceReviewStatus();
        }
        else
        {
            OrderingApiTrace.LogOrderProceedingToStockValidation(_logger, orderToUpdate.Id);
            orderToUpdate.SetAwaitingValidationStatus();
        }

        return await _orderRepository.UnitOfWork.SaveEntitiesAsync(cancellationToken);
    }
}


// Use for Idempotency in Command process
public class SetAwaitingValidationIdentifiedOrderStatusCommandHandler : IdentifiedCommandHandler<SetAwaitingValidationOrderStatusCommand, bool>
{
    public SetAwaitingValidationIdentifiedOrderStatusCommandHandler(
        IMediator mediator,
        IRequestManager requestManager,
        ILogger<IdentifiedCommandHandler<SetAwaitingValidationOrderStatusCommand, bool>> logger)
        : base(mediator, requestManager, logger)
    {
    }

    protected override bool CreateResultForDuplicateRequest()
    {
        return true; // Ignore duplicate requests for processing order.
    }
}
