namespace eShop.Ordering.API.Application.Compliance;

/// <summary>
/// Call-site guidance for MS-17 (release/reject). Ordering does not implement those
/// endpoints here; inject <see cref="IComplianceAuditLogger"/> and invoke these helpers
/// after a successful status transition when <c>FeatureFlags:ComplianceAuditLogging</c> is on.
/// </summary>
public static class ComplianceAuditHooks
{
    /// <summary>
    /// MS-17 release handler hook: after releasing a held order to continue processing,
    /// record who/when/why. Pass reviewer subject id as <paramref name="actor"/> (not name).
    /// </summary>
    public static void RecordReleaseIfEnabled(
        IComplianceAuditLogger auditLogger,
        bool auditLoggingEnabled,
        int orderId,
        string actor,
        string reason,
        DateTimeOffset? occurredAtUtc = null)
    {
        if (!auditLoggingEnabled)
        {
            return;
        }

        auditLogger.LogRelease(
            orderId,
            actor,
            reason,
            occurredAtUtc ?? DateTimeOffset.UtcNow);
    }

    /// <summary>
    /// MS-17 reject handler hook: after rejecting/cancelling a held order,
    /// record who/when/why. Pass reviewer subject id as <paramref name="actor"/> (not name).
    /// </summary>
    public static void RecordRejectIfEnabled(
        IComplianceAuditLogger auditLogger,
        bool auditLoggingEnabled,
        int orderId,
        string actor,
        string reason,
        DateTimeOffset? occurredAtUtc = null)
    {
        if (!auditLoggingEnabled)
        {
            return;
        }

        auditLogger.LogReject(
            orderId,
            actor,
            reason,
            occurredAtUtc ?? DateTimeOffset.UtcNow);
    }
}
