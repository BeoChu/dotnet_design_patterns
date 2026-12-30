namespace Creational.AbstractFactory.WithoutPattern;

public sealed class WindowsButton
{
    public void Render() => Console.WriteLine("Rendered Windows button.");
}

public sealed class WindowsCheckbox
{
    public void Render() => Console.WriteLine("Rendered Windows checkbox.");
}

public sealed class MacButton
{
    public void Render() => Console.WriteLine("Rendered macOS button.");
}

public sealed class MacCheckbox
{
    public void Render() => Console.WriteLine("Rendered macOS checkbox.");
}

public static class Program
{
    public static void Main()
    {
        // Components are selected independently, so a UI can mix platform families.
        var checkoutButton = new WindowsButton();
        var rememberCardCheckbox = new MacCheckbox();

        Console.WriteLine("E-commerce checkout UI:");
        checkoutButton.Render();
        rememberCardCheckbox.Render();
    }
}
