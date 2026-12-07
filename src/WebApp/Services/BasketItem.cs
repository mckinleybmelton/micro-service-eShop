using System.Text.Json.Serialization;
using eShop.WebAppComponents.Catalog;

namespace eShop.WebApp.Services;

public class BasketItem
{
    public required string Id { get; set; }
    public int ProductId { get; set; }
    public required string ProductName { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal OldUnitPrice { get; set; }
    public int Quantity { get; set; }

    /// <summary>
    /// Classification stamped from Catalog when FeatureFlags:CarryExportClassification is enabled.
    /// Carried into CreateOrder; Ordering does not call Catalog at checkout.
    /// </summary>
    [JsonConverter(typeof(NullableExportClassificationJsonConverter))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ExportClassification? ExportClassification { get; set; }
}
