namespace eShop.Ordering.API.Application.Compliance;

/// <summary>
/// Structured compliance audit trail (who, when, why) keyed by order ID.
/// Never log customer names, addresses, or payment details.
/// <para>
/// Hold, release, and reject handlers call these methods via <see cref="ComplianceAuditHooks"/>
/// when <c>FeatureFlags:ComplianceAuditLogging</c> is enabled.
/// </para>
/// </summary>
public interface IComplianceAuditLogger
{
    /// <summary>
    /// Records that an order was placed on compliance hold.
    /// </summary>
    /// <param name="orderId">Order identifier (required on every audit line).</param>
    /// <param name="actor">Who triggered the hold (e.g. "system" for automatic holds).</param>
    /// <param name="reason">Why the order was held (no PII).</param>
    /// <param name="occurredAtUtc">When the action occurred (UTC).</param>
    void LogHold(int orderId, string actor, string reason, DateTimeOffset occurredAtUtc);

    /// <summary>
    /// Records that a compliance reviewer released a held order.
    /// Hook for MS-17 release command handler — do not call until that API exists.
    /// </summary>
    /// <param name="orderId">Order identifier.</param>
    /// <param name="actor">Reviewer identity (user id / subject), not display name.</param>
    /// <param name="reason">Why the order was released (no PII).</param>
    /// <param name="occurredAtUtc">When the action occurred (UTC).</param>
    void LogRelease(int orderId, string actor, string reason, DateTimeOffset occurredAtUtc);

    /// <summary>
    /// Records that a compliance reviewer rejected a held order.
    /// Hook for MS-17 reject command handler — do not call until that API exists.
    /// </summary>
    /// <param name="orderId">Order identifier.</param>
    /// <param name="actor">Reviewer identity (user id / subject), not display name.</param>
    /// <param name="reason">Why the order was rejected (no PII).</param>
    /// <param name="occurredAtUtc">When the action occurred (UTC).</param>
    void LogReject(int orderId, string actor, string reason, DateTimeOffset occurredAtUtc);
}
