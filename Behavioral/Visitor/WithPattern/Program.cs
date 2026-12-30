namespace Behavioral.Visitor.WithPattern;

public interface IProductVisitor
{
    void Visit(PhysicalProduct product);
    void Visit(DigitalProduct product);
    void Visit(SubscriptionProduct product);
}

public interface IProduct { string Name { get; } decimal Price { get; } void Accept(IProductVisitor visitor); }
public sealed record PhysicalProduct(string Name, decimal Price, decimal WeightKg) : IProduct { public void Accept(IProductVisitor visitor) => visitor.Visit(this); }
public sealed record DigitalProduct(string Name, decimal Price, decimal FileSizeGb) : IProduct { public void Accept(IProductVisitor visitor) => visitor.Visit(this); }
public sealed record SubscriptionProduct(string Name, decimal Price, int Months) : IProduct { public void Accept(IProductVisitor visitor) => visitor.Visit(this); }

public sealed class ProductPriceCalculator : IProductVisitor
{
    public decimal Total { get; private set; }
    public void Visit(PhysicalProduct product) => Total += product.Price;
    public void Visit(DigitalProduct product) => Total += product.Price;
    public void Visit(SubscriptionProduct product) => Total += product.Price;
}

public sealed class ProductReportGenerator : IProductVisitor
{
    public void Visit(PhysicalProduct product) => Console.WriteLine(FormattableString.Invariant($"{product.Name}: physical, {product.WeightKg:0.0} kg"));
    public void Visit(DigitalProduct product) => Console.WriteLine(FormattableString.Invariant($"{product.Name}: digital, {product.FileSizeGb:0.0} GB"));
    public void Visit(SubscriptionProduct product) => Console.WriteLine($"{product.Name}: subscription, {product.Months} months");
}

public sealed class ProductTaxCalculator : IProductVisitor
{
    public decimal TotalTax { get; private set; }
    public void Visit(PhysicalProduct product) => TotalTax += product.Price * 0.1m;
    public void Visit(DigitalProduct product) => TotalTax += product.Price * 0.05m;
    public void Visit(SubscriptionProduct product) => TotalTax += product.Price * 0.08m;
}

public static class Program
{
    public static void Main()
    {
        IProduct[] products = [new PhysicalProduct("Keyboard", 80m, 1.2m), new DigitalProduct("Design Guide", 20m, 0.5m), new SubscriptionProduct("Premium Plan", 30m, 1)];
        var report = new ProductReportGenerator();
        foreach (var product in products) product.Accept(report);
        var priceCalculator = new ProductPriceCalculator();
        var taxCalculator = new ProductTaxCalculator();
        foreach (var product in products) { product.Accept(priceCalculator); product.Accept(taxCalculator); }
        Console.WriteLine(FormattableString.Invariant($"Catalog total: USD {priceCalculator.Total:0.00}"));
        Console.WriteLine(FormattableString.Invariant($"Tax total: USD {taxCalculator.TotalTax:0.00}"));
    }
}
