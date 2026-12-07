using System.Text.Json;
using eShop.Catalog.API.Configuration;
using eShop.Catalog.API.IntegrationEvents.Events;
using eShop.Catalog.API.Model;

namespace eShop.Application.UnitTests;

[TestClass]
public class CatalogItemClassificationChangedTests
{
    [TestMethod]
    public void Event_uses_product_id_and_classification_strings()
    {
        var evt = new CatalogItemClassificationChangedIntegrationEvent(
            ProductId: 42,
            OldClassification: nameof(ExportClassification.Controlled),
            NewClassification: nameof(ExportClassification.Unrestricted));

        Assert.AreEqual(42, evt.ProductId);
        Assert.AreEqual("Controlled", evt.OldClassification);
        Assert.AreEqual("Unrestricted", evt.NewClassification);
        Assert.AreNotEqual(Guid.Empty, evt.Id);
    }

    [TestMethod]
    public void Feature_flag_defaults_to_off()
    {
        var options = new CatalogFeatureOptions();

        Assert.IsFalse(options.CatalogItemClassificationChanged);
    }

    [TestMethod]
    public void Catalog_item_defaults_export_classification_to_controlled()
    {
        var item = new CatalogItem("Widget");

        Assert.AreEqual(ExportClassification.Controlled, item.ExportClassification);
    }

    [TestMethod]
    public void Export_classification_json_round_trips_as_string_names()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        var json = JsonSerializer.Serialize(ExportClassification.Unrestricted, options);
        var parsed = JsonSerializer.Deserialize<ExportClassification>(json, options);

        Assert.AreEqual("\"Unrestricted\"", json);
        Assert.AreEqual(ExportClassification.Unrestricted, parsed);
    }

    [TestMethod]
    public void Export_classification_json_maps_unknown_values_to_controlled()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        var parsed = JsonSerializer.Deserialize<ExportClassification>("\"NotARealValue\"", options);

        Assert.AreEqual(ExportClassification.Controlled, parsed);
    }

    [TestMethod]
    public void ShouldPublishClassificationChanged_requires_modification_and_feature_flag()
    {
        Assert.IsFalse(CatalogClassificationChangeRules.ShouldPublish(classificationModified: true, featureEnabled: false));
        Assert.IsFalse(CatalogClassificationChangeRules.ShouldPublish(classificationModified: false, featureEnabled: true));
        Assert.IsTrue(CatalogClassificationChangeRules.ShouldPublish(classificationModified: true, featureEnabled: true));
    }

    [TestMethod]
    public void BuildEvent_emits_old_and_new_classification_strings()
    {
        var evt = CatalogClassificationChangeRules.BuildEvent(
            productId: 7,
            oldClassification: ExportClassification.Controlled,
            newClassification: ExportClassification.Unrestricted);

        Assert.AreEqual(7, evt.ProductId);
        Assert.AreEqual("Controlled", evt.OldClassification);
        Assert.AreEqual("Unrestricted", evt.NewClassification);
    }
}
