namespace Creational.Prototype.WithPattern;

public interface IProductPrototype
{
    IProductPrototype Clone();
}

public sealed class ProductConfiguration : IProductPrototype
{
    public ProductConfiguration(string name, decimal price, List<string> accessories)
    {
        Name = name;
        Price = price;
        Accessories = accessories;
    }

    public string Name { get; set; }
    public decimal Price { get; set; }
    public List<string> Accessories { get; }

    public IProductPrototype Clone() => new ProductConfiguration(Name, Price, [.. Accessories]);
}

public static class Program
{
    public static void Main()
    {
        var template = new ProductConfiguration("Starter Laptop", 999m, ["Charger", "Sleeve"]);
        var customerCopy = (ProductConfiguration)template.Clone();
        customerCopy.Name = "Starter Laptop - Student Bundle";
        customerCopy.Accessories.Add("Wireless Mouse");

        Console.WriteLine(FormattableString.Invariant($"Template: {template.Name}, USD {template.Price:0.00}, accessories: {string.Join(", ", template.Accessories)}"));
        Console.WriteLine(FormattableString.Invariant($"Copy: {customerCopy.Name}, USD {customerCopy.Price:0.00}, accessories: {string.Join(", ", customerCopy.Accessories)}"));
    }
}
