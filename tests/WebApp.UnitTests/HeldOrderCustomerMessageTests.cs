using eShop.WebApp.Services.ComplianceHold;

namespace eShop.WebApp.UnitTests;

[TestClass]
public class HeldOrderCustomerMessageTests
{
    [TestMethod]
    public void Text_MatchesRequiredCustomerCopy()
    {
        Assert.AreEqual(
            "Your order is being reviewed. We'll contact you within two business days.",
            HeldOrderCustomerMessage.Text);
    }

    [TestMethod]
    public void ShouldDisplay_WhenFlagEnabledAndStatusIsAwaitingComplianceReview_ReturnsTrue()
    {
        Assert.IsTrue(HeldOrderCustomerMessage.ShouldDisplay("AwaitingComplianceReview", complianceHoldEnabled: true));
    }

    [TestMethod]
    public void ShouldDisplay_WhenFlagEnabledAndStatusDiffersByCase_ReturnsTrue()
    {
        Assert.IsTrue(HeldOrderCustomerMessage.ShouldDisplay("awaitingcompliancereview", complianceHoldEnabled: true));
    }

    [TestMethod]
    public void ShouldDisplay_WhenFlagDisabled_ReturnsFalse()
    {
        Assert.IsFalse(HeldOrderCustomerMessage.ShouldDisplay("AwaitingComplianceReview", complianceHoldEnabled: false));
    }

    [TestMethod]
    public void ShouldDisplay_WhenStatusIsNotHeld_ReturnsFalse()
    {
        Assert.IsFalse(HeldOrderCustomerMessage.ShouldDisplay("Submitted", complianceHoldEnabled: true));
        Assert.IsFalse(HeldOrderCustomerMessage.ShouldDisplay("AwaitingValidation", complianceHoldEnabled: true));
        Assert.IsFalse(HeldOrderCustomerMessage.ShouldDisplay(null, complianceHoldEnabled: true));
        Assert.IsFalse(HeldOrderCustomerMessage.ShouldDisplay("", complianceHoldEnabled: true));
    }
}
