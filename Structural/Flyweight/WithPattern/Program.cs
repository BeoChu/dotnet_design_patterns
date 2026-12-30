namespace Structural.Flyweight.WithPattern;

public sealed record ProductDetails(string Brand, string Category, string Specifications);

public sealed record CatalogEntry(string Id, ProductDetails Details, decimal Price, int Inventory);

public sealed class ProductDetailsFactory
{
    private readonly Dictionary<string, ProductDetails> _shared = [];
    public int CreatedCount { get; private set; }

    public ProductDetails Get(string model)
    {
        if (_shared.TryGetValue(model, out var details))
            return details;

        details = new ProductDetails("Acme", "Accessories", $"Model={model}; Warranty=2 years");
        _shared.Add(model, details);
        CreatedCount++;
        return details;
    }
}

public static class Program
{
    public static void Main()
    {
        var factory = new ProductDetailsFactory();
        var entries = new List<CatalogEntry>();
        for (var index = 1; index <= 1000; index++)
        {
            var model = index % 2 == 0 ? "Keyboard" : "Mouse";
            entries.Add(new CatalogEntry($"SKU-{index:0000}", factory.Get(model), 25m + index % 50, index % 20));
        }

        Console.WriteLine($"Catalog entries: {entries.Count}");
        Console.WriteLine($"Shared product detail objects created: {factory.CreatedCount}");
        Console.WriteLine($"First two entries share details: {ReferenceEquals(entries[0].Details, entries[2].Details)}");
    }
}
