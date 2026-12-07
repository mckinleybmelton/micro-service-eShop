using eShop.Catalog.API.IntegrationEvents.Events;

namespace eShop.Catalog.FunctionalTests;

public class CatalogClassificationLoggingContractTests
{
    [Fact]
    public void Classification_changed_event_exposes_catalog_item_id_for_structured_logging()
    {
        var evt = new CatalogItemClassificationChangedIntegrationEvent(
            ProductId: 17,
            OldClassification: "Controlled",
            NewClassification: "Unrestricted");

        Assert.Equal(17, evt.ProductId);
        Assert.Equal("Controlled", evt.OldClassification);
        Assert.Equal("Unrestricted", evt.NewClassification);
        Assert.NotEqual(Guid.Empty, evt.Id);
    }
}
