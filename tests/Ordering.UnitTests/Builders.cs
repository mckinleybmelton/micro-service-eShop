using eShop.Ordering.Domain.AggregatesModel.OrderAggregate;

namespace eShop.Ordering.UnitTests.Domain;

public class AddressBuilder
{
    private string _country = "country";

    public AddressBuilder WithCountry(string country)
    {
        _country = country;
        return this;
    }

    public Address Build()
    {
        return new Address("street", "city", "state", _country, "zipcode");
    }
}

public class OrderBuilder
{
    private readonly Order order;

    public OrderBuilder(Address address)
    {
        order = new Order(
            "userId",
            "fakeName",
            address,
            paymentToken: "pm_test_123");
    }

    public OrderBuilder AddOne(
        int productId,
        string productName,
        decimal unitPrice,
        decimal discount,
        string pictureUrl,
        int units = 1,
        ExportClassification exportClassification = ExportClassification.Unrestricted)
    {
        order.AddOrderItem(productId, productName, unitPrice, discount, pictureUrl, units, exportClassification);
        return this;
    }

    public Order Build()
    {
        return order;
    }
}
