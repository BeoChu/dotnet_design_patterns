namespace Creational.Prototype.WithoutPattern;

public sealed class ProductConfiguration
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
}

public static class Program
{
    public static void Main()
    {
        var template = new ProductConfiguration("Starter Laptop", 999m, ["Charger", "Sleeve"]);

        // A manual copy is easy to get wrong when new fields are added.
        var customerCopy = new ProductConfiguration(template.Name, template.Price, template.Accessories);
        customerCopy.Name = "Starter Laptop - Student Bundle";
        customerCopy.Accessories.Add("Wireless Mouse");

        Console.WriteLine(FormattableString.Invariant($"Template: {template.Name}, USD {template.Price:0.00}, accessories: {string.Join(", ", template.Accessories)}"));
        Console.WriteLine(FormattableString.Invariant($"Copy: {customerCopy.Name}, USD {customerCopy.Price:0.00}, accessories: {string.Join(", ", customerCopy.Accessories)}"));
    }
}
