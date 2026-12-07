namespace eShop.Ordering.API.Application.Commands;

public record ReleaseComplianceOrderCommand(int OrderNumber) : IRequest<bool>;
