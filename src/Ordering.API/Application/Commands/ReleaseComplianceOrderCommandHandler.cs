namespace eShop.Ordering.API.Application.Commands;

using eShop.Ordering.API.Application.Compliance;
using eShop.Ordering.API.Application.Configuration;
using Microsoft.Extensions.Options;

public class ReleaseComplianceOrderCommandHandler : IRequestHandler<ReleaseComplianceOrderCommand, bool>
{
    public const string DefaultReleaseReason = "Released by compliance reviewer";

    private readonly IOrderRepository _orderRepository;
    private readonly IOptions<OrderingFeatureOptions> _featureOptions;
    private readonly IComplianceAuditLogger _complianceAuditLogger;
    private readonly IIdentityService _identityService;
    private readonly ILogger<ReleaseComplianceOrderCommandHandler> _logger;

    public ReleaseComplianceOrderCommandHandler(
        IOrderRepository orderRepository,
        IOptions<OrderingFeatureOptions> featureOptions,
        IComplianceAuditLogger complianceAuditLogger,
        IIdentityService identityService,
        ILogger<ReleaseComplianceOrderCommandHandler> logger)
    {
        _orderRepository = orderRepository;
        _featureOptions = featureOptions;
        _complianceAuditLogger = complianceAuditLogger;
        _identityService = identityService;
        _logger = logger;
    }

    /// <summary>
    /// Releases an order from AwaitingComplianceReview so it continues to stock validation.
    /// Gated by FeatureFlags:ComplianceHold (off by default).
    /// </summary>
    public async Task<bool> Handle(ReleaseComplianceOrderCommand command, CancellationToken cancellationToken)
    {
        if (!_featureOptions.Value.ComplianceHold)
        {
            _logger.LogWarning(
                "Compliance release ignored because FeatureFlags:ComplianceHold is disabled. OrderNumber: {OrderNumber}",
                command.OrderNumber);
            return false;
        }

        var orderToUpdate = await _orderRepository.GetAsync(command.OrderNumber);
        if (orderToUpdate == null)
        {
            return false;
        }

        orderToUpdate.ReleaseFromComplianceReview();
        OrderingApiTrace.LogOrderReleasedFromComplianceReview(_logger, orderToUpdate.Id);

        ComplianceAuditHooks.RecordReleaseIfEnabled(
            _complianceAuditLogger,
            _featureOptions.Value.ComplianceAuditLogging,
            orderToUpdate.Id,
            ResolveActor(),
            DefaultReleaseReason);

        return await _orderRepository.UnitOfWork.SaveEntitiesAsync(cancellationToken);
    }

    private string ResolveActor()
    {
        var identity = _identityService.GetUserIdentity();
        return string.IsNullOrWhiteSpace(identity) ? ComplianceAuditLogger.SystemActor : identity;
    }
}

public class ReleaseComplianceOrderIdentifiedCommandHandler
    : IdentifiedCommandHandler<ReleaseComplianceOrderCommand, bool>
{
    public ReleaseComplianceOrderIdentifiedCommandHandler(
        IMediator mediator,
        IRequestManager requestManager,
        ILogger<IdentifiedCommandHandler<ReleaseComplianceOrderCommand, bool>> logger)
        : base(mediator, requestManager, logger)
    {
    }

    protected override bool CreateResultForDuplicateRequest()
    {
        return true;
    }
}
