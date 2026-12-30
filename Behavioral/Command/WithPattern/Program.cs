namespace Behavioral.Command.WithPattern;

public interface ICartCommand
{
    void Execute();
    void Undo();
}

public sealed class ShoppingCart
{
    private readonly Dictionary<string, int> _items = [];
    public int QuantityOf(string product) => _items.GetValueOrDefault(product);
    public void AddProduct(string product, int quantity) => _items[product] = QuantityOf(product) + quantity;
    public void RemoveProduct(string product) => _items.Remove(product);
    public void SetQuantity(string product, int quantity) { if (quantity == 0) _items.Remove(product); else _items[product] = quantity; }
    public void Display() => Console.WriteLine(string.Join(", ", _items.Select(item => $"{item.Key}: {item.Value}")));
}

public sealed class AddProductCommand(ShoppingCart cart, string product, int quantity) : ICartCommand
{
    public void Execute() => cart.AddProduct(product, quantity);
    public void Undo() => cart.SetQuantity(product, cart.QuantityOf(product) - quantity);
}

public sealed class RemoveProductCommand(ShoppingCart cart, string product) : ICartCommand
{
    private int _previousQuantity;
    public void Execute() { _previousQuantity = cart.QuantityOf(product); cart.RemoveProduct(product); }
    public void Undo() { if (_previousQuantity > 0) cart.SetQuantity(product, _previousQuantity); }
}

public sealed class UpdateQuantityCommand(ShoppingCart cart, string product, int quantity) : ICartCommand
{
    private int _previousQuantity;
    public void Execute() { _previousQuantity = cart.QuantityOf(product); cart.SetQuantity(product, quantity); }
    public void Undo() => cart.SetQuantity(product, _previousQuantity);
}

public sealed class CartCommandInvoker
{
    private readonly Stack<ICartCommand> _history = [];
    public void Execute(ICartCommand command) { command.Execute(); _history.Push(command); }
    public void UndoLast() { if (_history.TryPop(out var command)) command.Undo(); }
}

public static class Program
{
    public static void Main()
    {
        var cart = new ShoppingCart();
        var invoker = new CartCommandInvoker();
        invoker.Execute(new AddProductCommand(cart, "Keyboard", 1));
        invoker.Execute(new UpdateQuantityCommand(cart, "Keyboard", 2));
        invoker.Execute(new AddProductCommand(cart, "Mouse", 1));
        invoker.UndoLast();
        cart.Display();
    }
}
