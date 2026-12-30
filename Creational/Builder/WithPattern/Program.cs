namespace Creational.Builder.WithPattern;

public sealed record Order(
    string CustomerId,
    string ProductName,
    int Quantity,
    string? ShippingAddress,
    decimal Discount,
    bool GiftWrapped,
    string? PaymentInformation);

public sealed class OrderBuilder
{
    private string? _customerId;
    private string? _productName;
    private int _quantity;
    private string? _shippingAddress;
    private decimal _discount;
    private bool _giftWrapped;
    private string? _paymentInformation;

    public OrderBuilder ForCustomer(string customerId)
    {
        _customerId = customerId;
        return this;
    }

    public OrderBuilder WithProduct(string productName, int quantity)
    {
        _productName = productName;
        _quantity = quantity;
        return this;
    }

    public OrderBuilder ShipTo(string address)
    {
        _shippingAddress = address;
        return this;
    }

    public OrderBuilder WithDiscount(decimal discount)
    {
        _discount = discount;
        return this;
    }

    public OrderBuilder GiftWrapped()
    {
        _giftWrapped = true;
        return this;
    }

    public OrderBuilder PayWith(string paymentInformation)
    {
        _paymentInformation = paymentInformation;
        return this;
    }

    public Order Build()
    {
        if (string.IsNullOrWhiteSpace(_customerId))
            throw new InvalidOperationException("A customer is required.");
        if (string.IsNullOrWhiteSpace(_productName) || _quantity <= 0)
            throw new InvalidOperationException("A product and positive quantity are required.");
        if (_discount < 0)
            throw new InvalidOperationException("Discount cannot be negative.");

        return new Order(_customerId, _productName, _quantity, _shippingAddress,
            _discount, _giftWrapped, _paymentInformation);
    }
}

public static class Program
{
    public static void Main()
    {
        var order = new OrderBuilder()
            .ForCustomer("CUST-42")
            .WithProduct("Mechanical Keyboard", 1)
            .ShipTo("42 Nguyen Trai Street, Ho Chi Minh City")
            .WithDiscount(10m)
            .GiftWrapped()
            .PayWith("Visa ending in 4242")
            .Build();

        Console.WriteLine($"Order for {order.CustomerId}: {order.Quantity} x {order.ProductName}");
        Console.WriteLine(FormattableString.Invariant($"Ship to: {order.ShippingAddress}; discount: USD {order.Discount:0.00}; gift wrap: {order.GiftWrapped}"));
        Console.WriteLine($"Payment: {order.PaymentInformation}");
    }
}
