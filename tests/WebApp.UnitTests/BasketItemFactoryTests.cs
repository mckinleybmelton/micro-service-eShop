using System.Text.Json;
using eShop.WebApp.Services;
using eShop.WebAppComponents.Catalog;

namespace eShop.WebApp.UnitTests;

[TestClass]
public class BasketItemFactoryTests
{
    private static CatalogItem Catalog(ExportClassification? classification = null) =>
        new(
            Id: 42,
            Name: "Flap hinge",
            Description: "desc",
            Price: 12.5m,
            PictureUrl: "pic",
            CatalogBrandId: 1,
            CatalogBrand: new CatalogBrand(1, "Gulfstream"),
            CatalogTypeId: 2,
            CatalogType: new CatalogItemType(2, "Part"),
            ExportClassification: classification);

    [TestMethod]
    public void FromCatalog_flag_off_does_not_stamp_classification()
    {
        var item = BasketItemFactory.FromCatalog(Catalog(ExportClassification.Unrestricted), quantity: 2, carryExportClassification: false);

        Assert.AreEqual(42, item.ProductId);
        Assert.AreEqual(2, item.Quantity);
        Assert.IsNull(item.ExportClassification);
    }

    [TestMethod]
    public void FromCatalog_flag_on_stamps_unrestricted_from_catalog()
    {
        var item = BasketItemFactory.FromCatalog(Catalog(ExportClassification.Unrestricted), quantity: 1, carryExportClassification: true);

        Assert.AreEqual(ExportClassification.Unrestricted, item.ExportClassification);
    }

    [TestMethod]
    public void FromCatalog_flag_on_missing_catalog_classification_defaults_to_controlled()
    {
        var item = BasketItemFactory.FromCatalog(Catalog(classification: null), quantity: 1, carryExportClassification: true);

        Assert.AreEqual(ExportClassification.Controlled, item.ExportClassification);
    }

    [TestMethod]
    public void ResolveForBasket_flag_off_returns_null()
    {
        Assert.IsNull(ExportClassificationRules.ResolveForBasket(ExportClassification.Controlled, carryEnabled: false));
    }

    [TestMethod]
    public void CreateOrder_payload_serializes_export_classification_as_string()
    {
        var basketItem = BasketItemFactory.FromCatalog(Catalog(ExportClassification.Controlled), 1, carryExportClassification: true);
        var json = JsonSerializer.Serialize(basketItem);

        Assert.Contains("\"ExportClassification\":\"Controlled\"", json);
        Assert.Contains("\"ProductId\":42", json);
    }

    [TestMethod]
    public void CatalogItem_json_deserializes_export_classification()
    {
        const string json = """
            {"id":9,"name":"Bolt","description":"","price":1,"pictureUrl":"","catalogBrandId":1,"catalogBrand":{"id":1,"brand":"B"},"catalogTypeId":1,"catalogType":{"id":1,"type":"T"},"exportClassification":"Unrestricted"}
            """;

        var item = JsonSerializer.Deserialize<CatalogItem>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.IsNotNull(item);
        Assert.AreEqual(9, item.Id);
        Assert.AreEqual(ExportClassification.Unrestricted, item.ExportClassification);
    }
}
