using eShop.Ordering.API.Application.Compliance;
using eShop.Ordering.API.Application.Configuration;
using eShop.Ordering.Domain.AggregatesModel.OrderAggregate;
using eShop.Ordering.UnitTests.Domain;
using Microsoft.Extensions.Options;

namespace eShop.Ordering.UnitTests.Application;

[TestClass]
public class SetAwaitingValidationOrderStatusCommandHandlerTests
{
    private readonly IOrderRepository _orderRepository = Substitute.For<IOrderRepository>();
    private readonly IComplianceAuditLogger _complianceAuditLogger = Substitute.For<IComplianceAuditLogger>();
    private readonly ILogger<SetAwaitingValidationOrderStatusCommandHandler> _logger =
        Substitute.For<ILogger<SetAwaitingValidationOrderStatusCommandHandler>>();

    [TestMethod]
    public async Task Handle_holds_controlled_non_us_order_when_feature_enabled()
    {
        var order = CreateOrder("Germany", ExportClassification.Controlled);
        _orderRepository.GetAsync(Arg.Any<int>()).Returns(order);
        _orderRepository.UnitOfWork.SaveEntitiesAsync(Arg.Any<CancellationToken>()).Returns(true);

        var handler = CreateHandler(complianceHoldEnabled: true);
        var result = await handler.Handle(new SetAwaitingValidationOrderStatusCommand(1), CancellationToken.None);

        Assert.IsTrue(result);
        Assert.AreEqual(OrderStatus.AwaitingComplianceReview, order.OrderStatus);
    }

    [TestMethod]
    public async Task Handle_writes_compliance_audit_hold_when_audit_flag_enabled()
    {
        var order = CreateOrder("Germany", ExportClassification.Controlled);
        _orderRepository.GetAsync(Arg.Any<int>()).Returns(order);
        _orderRepository.UnitOfWork.SaveEntitiesAsync(Arg.Any<CancellationToken>()).Returns(true);

        var handler = CreateHandler(complianceHoldEnabled: true, complianceAuditLoggingEnabled: true);
        var result = await handler.Handle(new SetAwaitingValidationOrderStatusCommand(1), CancellationToken.None);

        Assert.IsTrue(result);
        _complianceAuditLogger.Received(1).LogHold(
            order.Id,
            ComplianceAuditLogger.SystemActor,
            ComplianceAuditLogger.AutomaticHoldReason,
            Arg.Any<DateTimeOffset>());
    }

    [TestMethod]
    public async Task Handle_skips_compliance_audit_hold_when_audit_flag_disabled()
    {
        var order = CreateOrder("Germany", ExportClassification.Controlled);
        _orderRepository.GetAsync(Arg.Any<int>()).Returns(order);
        _orderRepository.UnitOfWork.SaveEntitiesAsync(Arg.Any<CancellationToken>()).Returns(true);

        var handler = CreateHandler(complianceHoldEnabled: true, complianceAuditLoggingEnabled: false);
        var result = await handler.Handle(new SetAwaitingValidationOrderStatusCommand(1), CancellationToken.None);

        Assert.IsTrue(result);
        Assert.AreEqual(OrderStatus.AwaitingComplianceReview, order.OrderStatus);
        _complianceAuditLogger.DidNotReceiveWithAnyArgs().LogHold(default, default, default, default);
    }

    [TestMethod]
    public async Task Handle_continues_to_validation_when_feature_disabled()
    {
        var order = CreateOrder("Germany", ExportClassification.Controlled);
        _orderRepository.GetAsync(Arg.Any<int>()).Returns(order);
        _orderRepository.UnitOfWork.SaveEntitiesAsync(Arg.Any<CancellationToken>()).Returns(true);

        var handler = CreateHandler(complianceHoldEnabled: false);
        var result = await handler.Handle(new SetAwaitingValidationOrderStatusCommand(1), CancellationToken.None);

        Assert.IsTrue(result);
        Assert.AreEqual(OrderStatus.AwaitingValidation, order.OrderStatus);
        _complianceAuditLogger.DidNotReceiveWithAnyArgs().LogHold(default, default, default, default);
    }

    [TestMethod]
    public async Task Handle_continues_to_validation_for_unrestricted_non_us_order_when_feature_enabled()
    {
        var order = CreateOrder("Germany", ExportClassification.Unrestricted);
        _orderRepository.GetAsync(Arg.Any<int>()).Returns(order);
        _orderRepository.UnitOfWork.SaveEntitiesAsync(Arg.Any<CancellationToken>()).Returns(true);

        var handler = CreateHandler(complianceHoldEnabled: true);
        var result = await handler.Handle(new SetAwaitingValidationOrderStatusCommand(1), CancellationToken.None);

        Assert.IsTrue(result);
        Assert.AreEqual(OrderStatus.AwaitingValidation, order.OrderStatus);
    }

    [TestMethod]
    public async Task Handle_continues_to_validation_for_controlled_us_order_when_feature_enabled()
    {
        var order = CreateOrder("United States", ExportClassification.Controlled);
        _orderRepository.GetAsync(Arg.Any<int>()).Returns(order);
        _orderRepository.UnitOfWork.SaveEntitiesAsync(Arg.Any<CancellationToken>()).Returns(true);

        var handler = CreateHandler(complianceHoldEnabled: true);
        var result = await handler.Handle(new SetAwaitingValidationOrderStatusCommand(1), CancellationToken.None);

        Assert.IsTrue(result);
        Assert.AreEqual(OrderStatus.AwaitingValidation, order.OrderStatus);
    }

    [TestMethod]
    public async Task Handle_returns_false_when_order_missing()
    {
        _orderRepository.GetAsync(Arg.Any<int>()).Returns((Order)null);

        var handler = CreateHandler(complianceHoldEnabled: true);
        var result = await handler.Handle(new SetAwaitingValidationOrderStatusCommand(99), CancellationToken.None);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public async Task Handle_holds_when_classification_defaults_to_controlled_outside_us_and_feature_enabled()
    {
        // Omitting explicit classification uses Controlled default — must not silently skip hold.
        var address = new AddressBuilder().WithCountry("Japan").Build();
        var order = new OrderBuilder(address)
            .AddOne(1, "part", 10m, 0, string.Empty)
            .Build();

        _orderRepository.GetAsync(Arg.Any<int>()).Returns(order);
        _orderRepository.UnitOfWork.SaveEntitiesAsync(Arg.Any<CancellationToken>()).Returns(true);

        var handler = CreateHandler(complianceHoldEnabled: true);
        var result = await handler.Handle(new SetAwaitingValidationOrderStatusCommand(1), CancellationToken.None);

        Assert.IsTrue(result);
        Assert.AreEqual(ExportClassification.Controlled, order.OrderItems.Single().ExportClassification);
        Assert.AreEqual(OrderStatus.AwaitingComplianceReview, order.OrderStatus);
    }

    private SetAwaitingValidationOrderStatusCommandHandler CreateHandler(
        bool complianceHoldEnabled,
        bool complianceAuditLoggingEnabled = false)
    {
        var options = Options.Create(new OrderingFeatureOptions
        {
            ComplianceHold = complianceHoldEnabled,
            ComplianceAuditLogging = complianceAuditLoggingEnabled
        });
        return new SetAwaitingValidationOrderStatusCommandHandler(
            _orderRepository, options, _complianceAuditLogger, _logger);
    }

    private static Order CreateOrder(string country, ExportClassification classification)
    {
        var address = new AddressBuilder().WithCountry(country).Build();
        return new OrderBuilder(address)
            .AddOne(1, "part", 10m, 0, string.Empty, exportClassification: classification)
            .Build();
    }
}
