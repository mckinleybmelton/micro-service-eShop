namespace eShop.Ordering.API.Application.Configuration;

public class OrderingFeatureOptions
{
    public const string SectionName = "FeatureFlags";

    /// <summary>
    /// When enabled, Controlled items shipping outside the United States are held for compliance review,
    /// and compliance release/reject endpoints are available. Off by default.
    /// </summary>
    public bool ComplianceHold { get; set; }

    /// <summary>
    /// When enabled, hold / release / reject emit structured compliance audit logs (who, when, why)
    /// with order ID only — no customer names, addresses, or payment details. Off by default.
    /// </summary>
    public bool ComplianceAuditLogging { get; set; }
}
