namespace Structural.Bridge.WithoutPattern;

public sealed class OrderNotificationService
{
    public void Send(string notificationType, string channel, string orderId)
    {
        var message = notificationType switch
        {
            "confirmation" => $"Order {orderId} is confirmed.",
            "shipping" => $"Order {orderId} has shipped.",
            "payment" => $"Payment issue for order {orderId}.",
            _ => throw new ArgumentException("Unknown notification type.", nameof(notificationType))
        };

        var destination = channel switch
        {
            "email" => "Email",
            "sms" => "SMS",
            "push" => "Push",
            _ => throw new ArgumentException("Unknown delivery channel.", nameof(channel))
        };

        Console.WriteLine($"[{destination}] {message}");
    }
}

public static class Program
{
    public static void Main()
    {
        var notifications = new OrderNotificationService();
        notifications.Send("confirmation", "email", "ORD-3002");
        notifications.Send("shipping", "sms", "ORD-3002");
    }
}
