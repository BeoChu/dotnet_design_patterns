namespace Creational.Singleton.WithPattern;

public sealed class ApplicationConfiguration
{
    private static readonly Lazy<ApplicationConfiguration> LazyInstance =
        new(() => new ApplicationConfiguration("Production"));

    private ApplicationConfiguration(string environmentName)
    {
        EnvironmentName = environmentName;
    }

    public static ApplicationConfiguration Instance => LazyInstance.Value;
    public string EnvironmentName { get; }
}

public static class Program
{
    public static void Main()
    {
        var checkoutConfig = ApplicationConfiguration.Instance;
        var inventoryConfig = ApplicationConfiguration.Instance;

        Console.WriteLine($"Checkout uses {checkoutConfig.EnvironmentName} configuration.");
        Console.WriteLine($"Inventory uses {inventoryConfig.EnvironmentName} configuration.");
        Console.WriteLine($"Same instance: {ReferenceEquals(checkoutConfig, inventoryConfig)}");
    }
}
