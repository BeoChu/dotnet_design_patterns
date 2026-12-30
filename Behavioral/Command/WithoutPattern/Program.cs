namespace Behavioral.Command.WithoutPattern;

public sealed class ShoppingCart
{
    private readonly Dictionary<string, int> _items = [];
    public void Add(string product, int quantity) => _items[product] = _items.GetValueOrDefault(product) + quantity;
    public void Remove(string product) => _items.Remove(product);
    public void UpdateQuantity(string product, int quantity) => _items[product] = quantity;
    public void Display() => Console.WriteLine(string.Join(", ", _items.Select(item => $"{item.Key}: {item.Value}")));
}

public static class Program
{
    public static void Main()
    {
        var cart = new ShoppingCart();
        cart.Add("Keyboard", 1);
        cart.UpdateQuantity("Keyboard", 2);
        cart.Add("Mouse", 1);
        cart.Display();
    }
}
