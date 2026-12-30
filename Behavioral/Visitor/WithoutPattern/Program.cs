namespace Behavioral.Visitor.WithoutPattern;

public abstract record Product(string Name, decimal Price);
public sealed record PhysicalProduct(string Name, decimal Price, decimal WeightKg) : Product(Name, Price);
public sealed record DigitalProduct(string Name, decimal Price, decimal FileSizeGb) : Product(Name, Price);
public sealed record SubscriptionProduct(string Name, decimal Price, int Months) : Product(Name, Price);

public static class ProductOperations
{
    public static decimal CalculateTax(Product product) => product switch
    {
        PhysicalProduct => product.Price * 0.1m,
        DigitalProduct => product.Price * 0.05m,
        SubscriptionProduct => product.Price * 0.08m,
        _ => throw new ArgumentOutOfRangeException(nameof(product))
    };

    public static string Describe(Product product) => product switch
    {
        PhysicalProduct physical => $"{physical.Name}: physical, {physical.WeightKg} kg",
        DigitalProduct digital => $"{digital.Name}: digital, {digital.FileSizeGb} GB",
        SubscriptionProduct subscription => $"{subscription.Name}: subscription, {subscription.Months} months",
        _ => throw new ArgumentOutOfRangeException(nameof(product))
    };
}

public static class Program
{
    public static void Main()
    {
        Product product = new PhysicalProduct("Keyboard", 80m, 1.2m);
        Console.WriteLine(ProductOperations.Describe(product));
        Console.WriteLine(FormattableString.Invariant($"Tax: USD {ProductOperations.CalculateTax(product):0.00}"));
    }
}
