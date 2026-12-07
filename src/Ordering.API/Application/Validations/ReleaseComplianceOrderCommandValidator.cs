namespace eShop.Ordering.API.Application.Validations;

public class ReleaseComplianceOrderCommandValidator : AbstractValidator<ReleaseComplianceOrderCommand>
{
    public ReleaseComplianceOrderCommandValidator(ILogger<ReleaseComplianceOrderCommandValidator> logger)
    {
        RuleFor(order => order.OrderNumber).NotEmpty().WithMessage("No orderId found");

        if (logger.IsEnabled(LogLevel.Trace))
        {
            logger.LogTrace("INSTANCE CREATED - {ClassName}", GetType().Name);
        }
    }
}
