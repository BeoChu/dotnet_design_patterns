namespace Creational.AbstractFactory.WithPattern;

public interface IButton
{
    void Render();
}

public interface ICheckbox
{
    void Render();
}

public interface ICheckoutUiFactory
{
    IButton CreateButton();
    ICheckbox CreateCheckbox();
}

public sealed class WindowsButton : IButton
{
    public void Render() => Console.WriteLine("Rendered Windows button.");
}

public sealed class WindowsCheckbox : ICheckbox
{
    public void Render() => Console.WriteLine("Rendered Windows checkbox.");
}

public sealed class MacButton : IButton
{
    public void Render() => Console.WriteLine("Rendered macOS button.");
}

public sealed class MacCheckbox : ICheckbox
{
    public void Render() => Console.WriteLine("Rendered macOS checkbox.");
}

public sealed class WindowsCheckoutUiFactory : ICheckoutUiFactory
{
    public IButton CreateButton() => new WindowsButton();
    public ICheckbox CreateCheckbox() => new WindowsCheckbox();
}

public sealed class MacCheckoutUiFactory : ICheckoutUiFactory
{
    public IButton CreateButton() => new MacButton();
    public ICheckbox CreateCheckbox() => new MacCheckbox();
}

public sealed class CheckoutScreen(ICheckoutUiFactory factory)
{
    public void Render()
    {
        Console.WriteLine("E-commerce checkout UI:");
        factory.CreateButton().Render();
        factory.CreateCheckbox().Render();
    }
}

public static class Program
{
    public static void Main()
    {
        ICheckoutUiFactory factory = new MacCheckoutUiFactory();
        new CheckoutScreen(factory).Render();
    }
}
