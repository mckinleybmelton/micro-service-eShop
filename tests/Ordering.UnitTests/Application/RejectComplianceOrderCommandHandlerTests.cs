using eShop.Ordering.API.Application.Configuration;
using eShop.Ordering.Domain.AggregatesModel.OrderAggregate;
using eShop.Ordering.UnitTests.Domain;
using Microsoft.Extensions.Options;

namespace eShop.Ordering.UnitTests.Application;

[TestClass]
public class RejectComplianceOrderCommandHandlerTests
{
    private readonly IOrderRepository _orderRepository = Substitute.For<IOrderRepository>();
    private readonly ILogger<RejectComplianceOrderCommandHandler> _logger =
        Substitute.For<ILogger<RejectComplianceOrderCommandHandler>>();

    [TestMethod]
    public async Task Handle_rejects_held_order_when_feature_enabled()
    {
        var order = CreateHeldOrder();
        _orderRepository.GetAsync(Arg.Any<int>()).Returns(order);
        _orderRepository.UnitOfWork.SaveEntitiesAsync(Arg.Any<CancellationToken>()).Returns(true);

        var handler = CreateHandler(complianceHoldEnabled: true);
        var result = await handler.Handle(
            new RejectComplianceOrderCommand(1, "Restricted party match"),
            CancellationToken.None);

        Assert.IsTrue(result);
        Assert.AreEqual(OrderStatus.Cancelled, order.OrderStatus);
        Assert.AreEqual("Order rejected by compliance review: Restricted party match", order.Description);
    }

    [TestMethod]
    public async Task Handle_returns_false_when_feature_disabled()
    {
        var order = CreateHeldOrder();
        _orderRepository.GetAsync(Arg.Any<int>()).Returns(order);

        var handler = CreateHandler(complianceHoldEnabled: false);
        var result = await handler.Handle(
            new RejectComplianceOrderCommand(1, "Restricted party match"),
            CancellationToken.None);

        Assert.IsFalse(result);
        Assert.AreEqual(OrderStatus.AwaitingComplianceReview, order.OrderStatus);
        await _orderRepository.UnitOfWork.DidNotReceive()
            .SaveEntitiesAsync(Arg.Any<CancellationToken>());
    }

    [TestMethod]
    public async Task Handle_returns_false_when_order_missing()
    {
        _orderRepository.GetAsync(Arg.Any<int>()).Returns((Order)null);

        var handler = CreateHandler(complianceHoldEnabled: true);
        var result = await handler.Handle(
            new RejectComplianceOrderCommand(99, "Restricted party match"),
            CancellationToken.None);

        Assert.IsFalse(result);
    }

    private RejectComplianceOrderCommandHandler CreateHandler(bool complianceHoldEnabled)
    {
        var options = Options.Create(new OrderingFeatureOptions { ComplianceHold = complianceHoldEnabled });
        return new RejectComplianceOrderCommandHandler(_orderRepository, options, _logger);
    }

    private static Order CreateHeldOrder()
    {
        var address = new AddressBuilder().WithCountry("Canada").Build();
        var order = new OrderBuilder(address)
            .AddOne(1, "restricted-part", 10m, 0, string.Empty, exportClassification: ExportClassification.Controlled)
            .Build();
        order.SetAwaitingComplianceReviewStatus();
        return order;
    }
}
