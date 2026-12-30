namespace Behavioral.State.WithoutPattern;

public enum OrderStatus { Pending, Paid, Shipped, Delivered, Cancelled }

public sealed class OrderLifecycle
{
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    public void Pay() { if (Status != OrderStatus.Pending) { Console.WriteLine($"Cannot pay when {Status}."); return; } Status = OrderStatus.Paid; Console.WriteLine("Order paid."); }
    public void Ship() { if (Status != OrderStatus.Paid) { Console.WriteLine($"Cannot ship when {Status}."); return; } Status = OrderStatus.Shipped; Console.WriteLine("Order shipped."); }
    public void Deliver() { if (Status != OrderStatus.Shipped) { Console.WriteLine($"Cannot deliver when {Status}."); return; } Status = OrderStatus.Delivered; Console.WriteLine("Order delivered."); }
    public void Cancel() { if (Status is not (OrderStatus.Pending or OrderStatus.Paid)) { Console.WriteLine($"Cannot cancel when {Status}."); return; } Status = OrderStatus.Cancelled; Console.WriteLine("Order cancelled."); }
}

public static class Program
{
    public static void Main()
    {
        var order = new OrderLifecycle();
        order.Pay(); order.Ship(); order.Deliver(); order.Cancel();
    }
}
