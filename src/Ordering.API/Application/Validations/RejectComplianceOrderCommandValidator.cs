namespace eShop.Ordering.API.Application.Validations;

public class RejectComplianceOrderCommandValidator : AbstractValidator<RejectComplianceOrderCommand>
{
    public RejectComplianceOrderCommandValidator(ILogger<RejectComplianceOrderCommandValidator> logger)
    {
        RuleFor(order => order.OrderNumber).NotEmpty().WithMessage("No orderId found");
        RuleFor(order => order.Reason).NotEmpty().WithMessage("Rejection reason is required");

        if (logger.IsEnabled(LogLevel.Trace))
        {
            logger.LogTrace("INSTANCE CREATED - {ClassName}", GetType().Name);
        }
    }
}
