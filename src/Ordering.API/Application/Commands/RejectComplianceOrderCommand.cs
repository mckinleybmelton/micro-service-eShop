namespace eShop.Ordering.API.Application.Commands;

public record RejectComplianceOrderCommand(int OrderNumber, string Reason) : IRequest<bool>;
