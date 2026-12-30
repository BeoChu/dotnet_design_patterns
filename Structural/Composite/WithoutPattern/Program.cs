namespace Structural.Composite.WithoutPattern;

public sealed record Product(string Name, decimal Price);

public sealed class ProductCategory(string name)
{
    public string Name { get; } = name;
    public List<Product> Products { get; } = [];
    public List<ProductCategory> Categories { get; } = [];

    public decimal TotalPrice() => Products.Sum(product => product.Price) + Categories.Sum(category => category.TotalPrice());

    public void Display(string indent = "")
    {
        Console.WriteLine(FormattableString.Invariant($"{indent}{Name} (USD {TotalPrice():0.00})"));
        foreach (var product in Products)
            Console.WriteLine(FormattableString.Invariant($"{indent}  {product.Name} (USD {product.Price:0.00})"));
        foreach (var category in Categories)
            category.Display(indent + "  ");
    }
}

public static class Program
{
    public static void Main()
    {
        var catalog = new ProductCategory("Catalog");
        var computers = new ProductCategory("Computers");
        computers.Products.Add(new Product("Keyboard", 80m));
        catalog.Categories.Add(computers);
        catalog.Products.Add(new Product("Mouse", 25m));
        catalog.Display();
    }
}
