namespace Behavioral.Memento.WithPattern;

public sealed class ProductEditor(string name, string description, decimal price)
{
    private sealed record State(string Name, string Description, decimal Price);
    public sealed class Memento
    {
        private readonly State _state;
        internal Memento(string name, string description, decimal price) => _state = new State(name, description, price);
        internal void RestoreInto(ProductEditor editor) => editor.RestoreState(_state);
    }

    public string Name { get; private set; } = name;
    public string Description { get; private set; } = description;
    public decimal Price { get; private set; } = price;
    public void Edit(string name, string description, decimal price) { Name = name; Description = description; Price = price; }
    public Memento Save() => new(Name, Description, Price);
    public void Restore(Memento memento) => memento.RestoreInto(this);
    private void RestoreState(State state) { Name = state.Name; Description = state.Description; Price = state.Price; }
    public void Display() => Console.WriteLine(FormattableString.Invariant($"{Name} | {Description} | USD {Price:0.00}"));
}

public sealed class EditorHistory
{
    private readonly Stack<ProductEditor.Memento> _snapshots = [];
    public void Save(ProductEditor editor) => _snapshots.Push(editor.Save());
    public bool Undo(ProductEditor editor)
    {
        if (!_snapshots.TryPop(out var snapshot)) return false;
        editor.Restore(snapshot);
        return true;
    }
}

public static class Program
{
    public static void Main()
    {
        var editor = new ProductEditor("Desk Lamp", "Warm light", 35m);
        var history = new EditorHistory();
        history.Save(editor);
        editor.Edit("Premium Desk Lamp", "Adjustable warm light", 49m);
        Console.WriteLine("Edited:"); editor.Display();
        history.Undo(editor);
        Console.WriteLine("Restored:"); editor.Display();
    }
}
