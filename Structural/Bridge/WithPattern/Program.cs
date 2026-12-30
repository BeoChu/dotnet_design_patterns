namespace Structural.Bridge.WithPattern;

public interface INotificationChannel
{
    void Deliver(string message);
}

public sealed class EmailChannel : INotificationChannel
{
    public void Deliver(string message) => Console.WriteLine($"[Email] {message}");
}

public sealed class SmsChannel : INotificationChannel
{
    public void Deliver(string message) => Console.WriteLine($"[SMS] {message}");
}

public sealed class PushNotificationChannel : INotificationChannel
{
    public void Deliver(string message) => Console.WriteLine($"[Push] {message}");
}

public abstract class OrderNotification(INotificationChannel channel)
{
    protected abstract string CreateMessage(string orderId);
    public void Send(string orderId) => channel.Deliver(CreateMessage(orderId));
}

public sealed class OrderConfirmation(INotificationChannel channel) : OrderNotification(channel)
{
    protected override string CreateMessage(string orderId) => $"Order {orderId} is confirmed.";
}

public sealed class ShippingUpdate(INotificationChannel channel) : OrderNotification(channel)
{
    protected override string CreateMessage(string orderId) => $"Order {orderId} has shipped.";
}

public sealed class PaymentAlert(INotificationChannel channel) : OrderNotification(channel)
{
    protected override string CreateMessage(string orderId) => $"Payment issue for order {orderId}.";
}

public static class Program
{
    public static void Main()
    {
        new OrderConfirmation(new EmailChannel()).Send("ORD-3002");
        new ShippingUpdate(new SmsChannel()).Send("ORD-3002");
        new PaymentAlert(new PushNotificationChannel()).Send("ORD-3002");
    }
}
