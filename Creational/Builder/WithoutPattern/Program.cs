namespace Creational.Builder.WithoutPattern;

public sealed class Order
{
    public Order(
        string customerId,
        string productName,
        int quantity,
        string? shippingAddress,
        decimal discount,
        bool giftWrapped,
        string? paymentInformation)
    {
        CustomerId = customerId;
        ProductName = productName;
        Quantity = quantity;
        ShippingAddress = shippingAddress;
        Discount = discount;
        GiftWrapped = giftWrapped;
        PaymentInformation = paymentInformation;
    }

    public string CustomerId { get; }
    public string ProductName { get; }
    public int Quantity { get; }
    public string? ShippingAddress { get; }
    public decimal Discount { get; }
    public bool GiftWrapped { get; }
    public string? PaymentInformation { get; }
}

public static class Program
{
    public static void Main()
    {
        var order = new Order(
            "CUST-42",
            "Mechanical Keyboard",
            1,
            "42 Nguyen Trai Street, Ho Chi Minh City",
            10m,
            true,
            "Visa ending in 4242");

        Console.WriteLine($"Order for {order.CustomerId}: {order.Quantity} x {order.ProductName}");
        Console.WriteLine(FormattableString.Invariant($"Ship to: {order.ShippingAddress}; discount: USD {order.Discount:0.00}; gift wrap: {order.GiftWrapped}"));
        Console.WriteLine($"Payment: {order.PaymentInformation}");
    }
}
