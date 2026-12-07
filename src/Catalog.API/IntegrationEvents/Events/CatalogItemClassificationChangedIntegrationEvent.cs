namespace eShop.Catalog.API.IntegrationEvents.Events;

/// <summary>
/// Raised when a catalog item's export classification changes.
/// Payload is limited to catalog item identity and classification values (no customer PII).
/// </summary>
public record CatalogItemClassificationChangedIntegrationEvent(
    int ProductId,
    string OldClassification,
    string NewClassification) : IntegrationEvent;
