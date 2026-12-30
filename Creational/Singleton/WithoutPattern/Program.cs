namespace Creational.Singleton.WithoutPattern;

public sealed class ApplicationConfiguration
{
    public ApplicationConfiguration(string environmentName)
    {
        EnvironmentName = environmentName;
    }

    public string EnvironmentName { get; }
}

public static class Program
{
    public static void Main()
    {
        var checkoutConfig = new ApplicationConfiguration("Production");
        var inventoryConfig = new ApplicationConfiguration("Staging");

        Console.WriteLine($"Checkout uses {checkoutConfig.EnvironmentName} configuration.");
        Console.WriteLine($"Inventory uses {inventoryConfig.EnvironmentName} configuration.");
        Console.WriteLine($"Same instance: {ReferenceEquals(checkoutConfig, inventoryConfig)}");
    }
}
