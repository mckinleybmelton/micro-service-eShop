using System.Text.Json;
using eShop.Ordering.API.Extensions;
using eShop.Ordering.Domain.AggregatesModel.OrderAggregate;

namespace eShop.Ordering.UnitTests.Application;

[TestClass]
public class BasketItemClassificationMappingTests
{
    [TestMethod]
    public void ToOrderItemDTO_maps_omitted_classification_to_controlled()
    {
        var item = new BasketItem
        {
            Id = "1",
            ProductId = 10,
            ProductName = "part",
            UnitPrice = 5m,
            Quantity = 1,
            PictureUrl = string.Empty
            // ExportClassification intentionally omitted → null
        };

        var dto = item.ToOrderItemDTO();

        Assert.AreEqual(ExportClassification.Controlled, dto.ExportClassification);
    }

    [TestMethod]
    public void ToOrderItemDTO_preserves_explicit_unrestricted()
    {
        var item = new BasketItem
        {
            Id = "1",
            ProductId = 10,
            ProductName = "part",
            UnitPrice = 5m,
            Quantity = 1,
            PictureUrl = string.Empty,
            ExportClassification = ExportClassification.Unrestricted
        };

        var dto = item.ToOrderItemDTO();

        Assert.AreEqual(ExportClassification.Unrestricted, dto.ExportClassification);
    }

    [TestMethod]
    public void Json_deserialize_omitted_classification_is_null_then_maps_to_controlled()
    {
        const string json = """
            {"id":"1","productId":10,"productName":"part","unitPrice":5,"oldUnitPrice":0,"quantity":1,"pictureUrl":""}
            """;

        var item = JsonSerializer.Deserialize<BasketItem>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.IsNotNull(item);
        Assert.IsNull(item.ExportClassification);
        Assert.AreEqual(ExportClassification.Controlled, item.ToOrderItemDTO().ExportClassification);
    }

    [TestMethod]
    public void Json_deserialize_unknown_classification_becomes_controlled()
    {
        const string json = """
            {"id":"1","productId":10,"productName":"part","unitPrice":5,"oldUnitPrice":0,"quantity":1,"pictureUrl":"","exportClassification":"NotARealValue"}
            """;

        var item = JsonSerializer.Deserialize<BasketItem>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.IsNotNull(item);
        Assert.AreEqual(ExportClassification.Controlled, item.ExportClassification);
        Assert.AreEqual(ExportClassification.Controlled, item.ToOrderItemDTO().ExportClassification);
    }

    [TestMethod]
    public void Json_deserialize_explicit_unrestricted_is_preserved()
    {
        const string json = """
            {"id":"1","productId":10,"productName":"part","unitPrice":5,"oldUnitPrice":0,"quantity":1,"pictureUrl":"","exportClassification":"Unrestricted"}
            """;

        var item = JsonSerializer.Deserialize<BasketItem>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.IsNotNull(item);
        Assert.AreEqual(ExportClassification.Unrestricted, item.ExportClassification);
        Assert.AreEqual(ExportClassification.Unrestricted, item.ToOrderItemDTO().ExportClassification);
    }
}
