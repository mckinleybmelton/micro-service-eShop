namespace eShop.Ordering.UnitTests.Domain;

using eShop.Ordering.Domain.AggregatesModel.OrderAggregate;
using eShop.Ordering.Domain.Events;

[TestClass]
public class ComplianceHoldTests
{
    [TestMethod]
    public void RequiresComplianceReview_false_for_unrestricted_items_outside_us()
    {
        var address = new AddressBuilder().WithCountry("Germany").Build();
        var order = new OrderBuilder(address)
            .AddOne(1, "widget", 10m, 0, string.Empty, exportClassification: ExportClassification.Unrestricted)
            .Build();

        Assert.IsFalse(order.RequiresComplianceReview());
    }

    [TestMethod]
    public void RequiresComplianceReview_false_for_controlled_items_shipping_to_us()
    {
        var address = new AddressBuilder().WithCountry("United States").Build();
        var order = new OrderBuilder(address)
            .AddOne(1, "restricted-part", 10m, 0, string.Empty, exportClassification: ExportClassification.Controlled)
            .Build();

        Assert.IsFalse(order.RequiresComplianceReview());
    }

    [TestMethod]
    public void RequiresComplianceReview_false_for_controlled_items_shipping_to_usa_alias()
    {
        var address = new AddressBuilder().WithCountry("USA").Build();
        var order = new OrderBuilder(address)
            .AddOne(1, "restricted-part", 10m, 0, string.Empty, exportClassification: ExportClassification.Controlled)
            .Build();

        Assert.IsFalse(order.RequiresComplianceReview());
    }

    [TestMethod]
    public void RequiresComplianceReview_true_for_controlled_item_outside_us()
    {
        var address = new AddressBuilder().WithCountry("Canada").Build();
        var order = new OrderBuilder(address)
            .AddOne(1, "unrestricted", 5m, 0, string.Empty, exportClassification: ExportClassification.Unrestricted)
            .AddOne(2, "restricted-part", 10m, 0, string.Empty, exportClassification: ExportClassification.Controlled)
            .Build();

        Assert.IsTrue(order.RequiresComplianceReview());
    }

    [TestMethod]
    public void RequiresComplianceReview_true_when_classification_omitted_defaults_to_controlled_outside_us()
    {
        // Safer default: missing classification is Controlled (over-hold).
        var address = new AddressBuilder().WithCountry("Germany").Build();
        var order = new OrderBuilder(address)
            .AddOne(1, "part-without-explicit-classification", 10m, 0, string.Empty)
            .Build();

        Assert.AreEqual(ExportClassification.Controlled, order.OrderItems.Single().ExportClassification);
        Assert.IsTrue(order.RequiresComplianceReview());
    }

    [TestMethod]
    public void FromOptional_null_resolves_to_controlled()
    {
        Assert.AreEqual(ExportClassification.Controlled, ExportClassificationRules.FromOptional(null));
        Assert.AreEqual(ExportClassification.Unrestricted,
            ExportClassificationRules.FromOptional(ExportClassification.Unrestricted));
    }

    [TestMethod]
    public void IsExportControlled_only_explicit_unrestricted_is_false()
    {
        Assert.IsFalse(ExportClassificationRules.IsExportControlled(ExportClassification.Unrestricted));
        Assert.IsTrue(ExportClassificationRules.IsExportControlled(ExportClassification.Controlled));
    }

    [TestMethod]
    public void SetAwaitingComplianceReviewStatus_sets_status_and_raises_domain_event()
    {
        var address = new AddressBuilder().WithCountry("France").Build();
        var order = new OrderBuilder(address)
            .AddOne(1, "restricted-part", 10m, 0, string.Empty, exportClassification: ExportClassification.Controlled)
            .Build();

        order.SetAwaitingComplianceReviewStatus();

        Assert.AreEqual(OrderStatus.AwaitingComplianceReview, order.OrderStatus);
        Assert.IsNotEmpty(order.DomainEvents.OfType<OrderStatusChangedToAwaitingComplianceReviewDomainEvent>().ToList());
    }

    [TestMethod]
    public void SetAwaitingComplianceReviewStatus_does_not_change_non_submitted_order()
    {
        var address = new AddressBuilder().WithCountry("France").Build();
        var order = new OrderBuilder(address)
            .AddOne(1, "restricted-part", 10m, 0, string.Empty, exportClassification: ExportClassification.Controlled)
            .Build();

        order.SetAwaitingValidationStatus();
        order.ClearDomainEvents();

        order.SetAwaitingComplianceReviewStatus();

        Assert.AreEqual(OrderStatus.AwaitingValidation, order.OrderStatus);
        Assert.IsEmpty(order.DomainEvents.OfType<OrderStatusChangedToAwaitingComplianceReviewDomainEvent>().ToList());
    }
}
