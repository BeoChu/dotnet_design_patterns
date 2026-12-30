namespace Behavioral.Iterator.WithPattern;

public sealed record Product(string Name, decimal Price);

public sealed class ProductCatalog : IEnumerable<Product>
{
    private readonly List<Product> _products = [];
    public void Add(Product product) => _products.Add(product);

    public IEnumerator<Product> GetEnumerator()
    {
        foreach (var product in _products)
            yield return product;
    }

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
}

public static class Program
{
    public static void Main()
    {
        var catalog = new ProductCatalog();
        catalog.Add(new Product("Keyboard", 80m));
        catalog.Add(new Product("Mouse", 25m));
        foreach (var product in catalog)
            Console.WriteLine(FormattableString.Invariant($"{product.Name}: USD {product.Price:0.00}"));
    }
}
