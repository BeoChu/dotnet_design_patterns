namespace Structural.Decorator.WithoutPattern;

public sealed class OrderPricing(decimal basePrice)
{
    public decimal Calculate(bool giftWrap, bool extendedWarranty, bool expressDelivery)
    {
        var total = basePrice;
        if (giftWrap) total += 5m;
        if (extendedWarranty) total += 20m;
        if (expressDelivery) total += 15m;
        return total;
    }
}

public static class Program
{
    public static void Main()
    {
        var pricing = new OrderPricing(100m);
        Console.WriteLine(FormattableString.Invariant($"Order total: USD {pricing.Calculate(giftWrap: true, extendedWarranty: true, expressDelivery: false):0.00}"));
    }
}
