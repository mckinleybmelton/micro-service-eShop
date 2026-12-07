namespace eShop.WebApp.Services.ComplianceHold;

/// <summary>
/// Customer-facing copy for orders held in <c>AwaitingComplianceReview</c> (GULF-7 / MS-18).
/// </summary>
public static class HeldOrderCustomerMessage
{
    public const string Text = "Your order is being reviewed. We'll contact you within two business days.";

    public const string AwaitingComplianceReviewStatus = "AwaitingComplianceReview";

    public static bool ShouldDisplay(string? orderStatus, bool complianceHoldEnabled) =>
        complianceHoldEnabled
        && string.Equals(orderStatus, AwaitingComplianceReviewStatus, StringComparison.OrdinalIgnoreCase);
}
