namespace Behavioral.Iterator.WithoutPattern;

public sealed record Product(string Name, decimal Price);

public static class Program
{
    public static void Main()
    {
        var productStorage = new List<Product> { new("Keyboard", 80m), new("Mouse", 25m) };
        for (var index = 0; index < productStorage.Count; index++)
            Console.WriteLine(FormattableString.Invariant($"{productStorage[index].Name}: USD {productStorage[index].Price:0.00}"));
    }
}
