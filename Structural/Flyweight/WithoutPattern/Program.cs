namespace Structural.Flyweight.WithoutPattern;

public sealed class CatalogEntry(string id, string brand, string category, string specifications, decimal price, int inventory)
{
    public string Id { get; } = id;
    public string Brand { get; } = brand;
    public string Category { get; } = category;
    public string Specifications { get; } = specifications;
    public decimal Price { get; } = price;
    public int Inventory { get; } = inventory;
}

public static class Program
{
    public static void Main()
    {
        var entries = new List<CatalogEntry>();
        for (var index = 1; index <= 1000; index++)
        {
            var model = index % 2 == 0 ? "Keyboard" : "Mouse";
            entries.Add(new CatalogEntry($"SKU-{index:0000}", "Acme", "Accessories", $"Model={model}; Warranty=2 years", 25m + index % 50, index % 20));
        }

        Console.WriteLine($"Catalog entries: {entries.Count}");
        Console.WriteLine($"Product detail objects created: {entries.Count}");
    }
}
