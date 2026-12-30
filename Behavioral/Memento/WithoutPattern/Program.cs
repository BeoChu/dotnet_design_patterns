namespace Behavioral.Memento.WithoutPattern;

public sealed class ProductEditor(string name, string description, decimal price)
{
    public string Name { get; set; } = name;
    public string Description { get; set; } = description;
    public decimal Price { get; set; } = price;
    public void Display() => Console.WriteLine(FormattableString.Invariant($"{Name} | {Description} | USD {Price:0.00}"));
}

public static class Program
{
    public static void Main()
    {
        var editor = new ProductEditor("Desk Lamp", "Warm light", 35m);
        var previousName = editor.Name;
        var previousDescription = editor.Description;
        var previousPrice = editor.Price;
        editor.Name = "Premium Desk Lamp";
        editor.Description = "Adjustable warm light";
        editor.Price = 49m;
        Console.WriteLine("Edited:"); editor.Display();
        editor.Name = previousName;
        editor.Description = previousDescription;
        editor.Price = previousPrice;
        Console.WriteLine("Restored:"); editor.Display();
    }
}
