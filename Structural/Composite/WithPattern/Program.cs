namespace Structural.Composite.WithPattern;

public interface ICatalogComponent
{
    decimal GetTotalPrice();
    void Display(string indent = "");
}

public sealed class Product(string name, decimal price) : ICatalogComponent
{
    public decimal GetTotalPrice() => price;
    public void Display(string indent = "") => Console.WriteLine(FormattableString.Invariant($"{indent}{name} (USD {price:0.00})"));
}

public sealed class ProductCategory(string name) : ICatalogComponent
{
    private readonly List<ICatalogComponent> _children = [];

    public void Add(ICatalogComponent component) => _children.Add(component);
    public bool Remove(ICatalogComponent component) => _children.Remove(component);
    public decimal GetTotalPrice() => _children.Sum(child => child.GetTotalPrice());

    public void Display(string indent = "")
    {
        Console.WriteLine(FormattableString.Invariant($"{indent}{name} (USD {GetTotalPrice():0.00})"));
        foreach (var child in _children)
            child.Display(indent + "  ");
    }
}

public static class Program
{
    public static void Main()
    {
        var catalog = new ProductCategory("Catalog");
        var computers = new ProductCategory("Computers");
        computers.Add(new Product("Keyboard", 80m));
        catalog.Add(computers);
        catalog.Add(new Product("Mouse", 25m));
        catalog.Display();
    }
}
