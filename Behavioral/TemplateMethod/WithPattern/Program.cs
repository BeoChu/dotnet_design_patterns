namespace Behavioral.TemplateMethod.WithPattern;

public abstract class OrderProcessingTemplate
{
    public void Process(string orderId)
    {
        ValidateOrder(orderId);
        ProcessPayment(orderId);
        UpdateInventory(orderId);
        ArrangeShipping(orderId);
        SendNotification(orderId);
    }

    protected abstract void ValidateOrder(string orderId);
    protected abstract void ProcessPayment(string orderId);
    protected virtual void UpdateInventory(string orderId) => Console.WriteLine("Inventory updated.");
    protected abstract void ArrangeShipping(string orderId);
    protected virtual void SendNotification(string orderId) => Console.WriteLine("Customer notified.");
}

public sealed class StandardOrderProcessor : OrderProcessingTemplate
{
    protected override void ValidateOrder(string orderId) => Console.WriteLine($"Validating standard order {orderId}.");
    protected override void ProcessPayment(string orderId) => Console.WriteLine("Processing card payment.");
    protected override void ArrangeShipping(string orderId) => Console.WriteLine("Domestic shipping arranged.");
}

public sealed class InternationalOrderProcessor : OrderProcessingTemplate
{
    protected override void ValidateOrder(string orderId) => Console.WriteLine($"Validating international order {orderId}.");
    protected override void ProcessPayment(string orderId) => Console.WriteLine("Processing international payment.");
    protected override void ArrangeShipping(string orderId) => Console.WriteLine("Customs and international shipping arranged.");
}

public static class Program
{
    public static void Main()
    {
        new StandardOrderProcessor().Process("ORD-4003");
        new InternationalOrderProcessor().Process("ORD-4004");
    }
}
