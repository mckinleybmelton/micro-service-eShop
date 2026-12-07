namespace eShop.Ordering.API.Application.Commands;

using eShop.Ordering.API.Application.Compliance;
using eShop.Ordering.API.Application.Configuration;
using Microsoft.Extensions.Options;

public class RejectComplianceOrderCommandHandler : IRequestHandler<RejectComplianceOrderCommand, bool>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IOptions<OrderingFeatureOptions> _featureOptions;
    private readonly IComplianceAuditLogger _complianceAuditLogger;
    private readonly IIdentityService _identityService;
    private readonly ILogger<RejectComplianceOrderCommandHandler> _logger;

    public RejectComplianceOrderCommandHandler(
        IOrderRepository orderRepository,
        IOptions<OrderingFeatureOptions> featureOptions,
        IComplianceAuditLogger complianceAuditLogger,
        IIdentityService identityService,
        ILogger<RejectComplianceOrderCommandHandler> logger)
    {
        _orderRepository = orderRepository;
        _featureOptions = featureOptions;
        _complianceAuditLogger = complianceAuditLogger;
        _identityService = identityService;
        _logger = logger;
    }

    /// <summary>
    /// Rejects an order in AwaitingComplianceReview and cancels it with a reason.
    /// Gated by FeatureFlags:ComplianceHold (off by default).
    /// </summary>
    public async Task<bool> Handle(RejectComplianceOrderCommand command, CancellationToken cancellationToken)
    {
        if (!_featureOptions.Value.ComplianceHold)
        {
            _logger.LogWarning(
                "Compliance reject ignored because FeatureFlags:ComplianceHold is disabled. OrderNumber: {OrderNumber}",
                command.OrderNumber);
            return false;
        }

        var orderToUpdate = await _orderRepository.GetAsync(command.OrderNumber);
        if (orderToUpdate == null)
        {
            return false;
        }

        orderToUpdate.RejectFromComplianceReview(command.Reason);
        OrderingApiTrace.LogOrderRejectedByComplianceReview(_logger, orderToUpdate.Id);

        ComplianceAuditHooks.RecordRejectIfEnabled(
            _complianceAuditLogger,
            _featureOptions.Value.ComplianceAuditLogging,
            orderToUpdate.Id,
            ResolveActor(),
            command.Reason);

        return await _orderRepository.UnitOfWork.SaveEntitiesAsync(cancellationToken);
    }

    private string ResolveActor()
    {
        var identity = _identityService.GetUserIdentity();
        return string.IsNullOrWhiteSpace(identity) ? ComplianceAuditLogger.SystemActor : identity;
    }
}

public class RejectComplianceOrderIdentifiedCommandHandler
    : IdentifiedCommandHandler<RejectComplianceOrderCommand, bool>
{
    public RejectComplianceOrderIdentifiedCommandHandler(
        IMediator mediator,
        IRequestManager requestManager,
        ILogger<IdentifiedCommandHandler<RejectComplianceOrderCommand, bool>> logger)
        : base(mediator, requestManager, logger)
    {
    }

    protected override bool CreateResultForDuplicateRequest()
    {
        return true;
    }
}
