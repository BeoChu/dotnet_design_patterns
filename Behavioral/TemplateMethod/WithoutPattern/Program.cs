namespace Behavioral.TemplateMethod.WithoutPattern;

public sealed class StandardOrderProcessor
{
    public void Process(string orderId)
    {
        Console.WriteLine($"Validating standard order {orderId}.");
        Console.WriteLine("Processing card payment.");
        Console.WriteLine("Inventory updated.");
        Console.WriteLine("Domestic shipping arranged.");
        Console.WriteLine("Customer notified.");
    }
}

public sealed class InternationalOrderProcessor
{
    public void Process(string orderId)
    {
        Console.WriteLine($"Validating international order {orderId}.");
        Console.WriteLine("Processing international payment.");
        Console.WriteLine("Inventory updated.");
        Console.WriteLine("Customs and international shipping arranged.");
        Console.WriteLine("Customer notified.");
    }
}

public static class Program
{
    public static void Main()
    {
        new StandardOrderProcessor().Process("ORD-4003");
        new InternationalOrderProcessor().Process("ORD-4004");
    }
}
