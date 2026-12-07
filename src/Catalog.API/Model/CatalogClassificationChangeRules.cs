using eShop.Catalog.API.IntegrationEvents.Events;

namespace eShop.Catalog.API.Model;

/// <summary>
/// Rules for publishing <see cref="CatalogItemClassificationChangedIntegrationEvent"/>.
/// </summary>
public static class CatalogClassificationChangeRules
{
    public static bool ShouldPublish(bool classificationModified, bool featureEnabled) =>
        classificationModified && featureEnabled;

    public static CatalogItemClassificationChangedIntegrationEvent BuildEvent(
        int productId,
        ExportClassification oldClassification,
        ExportClassification newClassification) =>
        new(productId, oldClassification.ToString(), newClassification.ToString());
}
