namespace eShop.WebApp.Services.Configuration;

public class WebAppFeatureOptions
{
    public const string SectionName = "FeatureFlags";

    /// <summary>
    /// When enabled, customers see the compliance-review message for orders in
    /// <c>AwaitingComplianceReview</c>. Align with Ordering's <c>FeatureFlags:ComplianceHold</c>.
    /// Off by default.
    /// </summary>
    public bool ComplianceHold { get; set; }
}
