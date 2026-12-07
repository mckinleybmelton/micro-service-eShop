using eShop.Ordering.Domain.AggregatesModel.OrderAggregate;

namespace eShop.Ordering.UnitTests.Domain;

[TestClass]
public class OrderItemExportClassificationTests
{
    [TestMethod]
    public void OrderItem_defaults_classification_to_controlled()
    {
        var item = new OrderItem(1, "part", 10m, 0m, "url", 1);

        Assert.AreEqual(ExportClassification.Controlled, item.ExportClassification);
    }

    [TestMethod]
    public void OrderItem_preserves_explicit_unrestricted()
    {
        var item = new OrderItem(1, "part", 10m, 0m, "url", 1, ExportClassification.Unrestricted);

        Assert.AreEqual(ExportClassification.Unrestricted, item.ExportClassification);
    }

    [TestMethod]
    public void AddOrderItem_carries_classification_onto_order()
    {
        var order = new OrderBuilder(new AddressBuilder().Build())
            .AddOne(7, "controlled-part", 20m, 0m, "url", 2, ExportClassification.Controlled)
            .Build();

        Assert.HasCount(1, order.OrderItems);
        Assert.AreEqual(ExportClassification.Controlled, order.OrderItems.Single().ExportClassification);
        Assert.AreEqual(7, order.OrderItems.Single().ProductId);
    }
}
