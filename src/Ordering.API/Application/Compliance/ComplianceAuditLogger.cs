namespace eShop.Ordering.API.Application.Compliance;

/// <summary>
/// Emits structured compliance audit logs. Field set is intentionally limited to
/// OrderId, Action, Actor, Reason, and OccurredAtUtc — never customer PII or payment data.
/// </summary>
public sealed partial class ComplianceAuditLogger(ILogger<ComplianceAuditLogger> logger) : IComplianceAuditLogger
{
    /// <summary>Automatic hold actor when grace-period processing places an order on hold.</summary>
    public const string SystemActor = "system";

    /// <summary>Default reason for automatic export-compliance holds.</summary>
    public const string AutomaticHoldReason =
        "Controlled item(s) shipping outside the United States";

    public void LogHold(int orderId, string actor, string reason, DateTimeOffset occurredAtUtc) =>
        LogAudit(logger, ComplianceAuditAction.Hold, orderId, actor, reason, occurredAtUtc);

    public void LogRelease(int orderId, string actor, string reason, DateTimeOffset occurredAtUtc) =>
        LogAudit(logger, ComplianceAuditAction.Release, orderId, actor, reason, occurredAtUtc);

    public void LogReject(int orderId, string actor, string reason, DateTimeOffset occurredAtUtc) =>
        LogAudit(logger, ComplianceAuditAction.Reject, orderId, actor, reason, occurredAtUtc);

    [LoggerMessage(
        EventId = 100,
        EventName = "ComplianceAudit",
        Level = LogLevel.Information,
        Message = "Compliance audit {Action} for order {OrderId} by {Actor} at {OccurredAtUtc}: {Reason}")]
    private static partial void LogAudit(
        ILogger logger,
        ComplianceAuditAction action,
        int orderId,
        string actor,
        string reason,
        DateTimeOffset occurredAtUtc);
}
