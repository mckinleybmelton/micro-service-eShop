using System.Text.Json.Serialization;
using eShop.Ordering.Domain.AggregatesModel.OrderAggregate;

namespace eShop.Ordering.API.Application.Models;

public class BasketItem
{
    public string Id { get; init; }
    public int ProductId { get; init; }
    public string ProductName { get; init; }
    public decimal UnitPrice { get; init; }
    public decimal OldUnitPrice { get; init; }
    public int Quantity { get; init; }
    public string PictureUrl { get; init; }

    /// <summary>
    /// Optional inbound classification from the basket. Null/omitted is resolved to Controlled
    /// when creating order lines (fail closed). Explicit Unrestricted is preserved.
    /// Property name aligns with CatalogItemClassificationChanged / catalog ExportClassification.
    /// </summary>
    [JsonConverter(typeof(NullableExportClassificationJsonConverter))]
    public ExportClassification? ExportClassification { get; init; }
}
