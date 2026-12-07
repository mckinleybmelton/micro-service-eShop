using eShop.WebAppComponents.Catalog;

namespace eShop.WebApp.Services;

/// <summary>
/// Builds checkout basket lines from Catalog item details (including optional export classification).
/// </summary>
public static class BasketItemFactory
{
    public static BasketItem FromCatalog(CatalogItem catalogItem, int quantity, bool carryExportClassification)
    {
        return new BasketItem
        {
            Id = Guid.NewGuid().ToString(),
            ProductId = catalogItem.Id,
            ProductName = catalogItem.Name,
            UnitPrice = catalogItem.Price,
            Quantity = quantity,
            ExportClassification = ExportClassificationRules.ResolveForBasket(
                catalogItem.ExportClassification,
                carryExportClassification)
        };
    }
}
