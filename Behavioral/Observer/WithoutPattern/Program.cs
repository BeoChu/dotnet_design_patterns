namespace Observer.WithoutPattern;

public enum OrderStatus
{
    Pending,
    Confirmed,
    Shipped
}

public sealed record Order(string Id, OrderStatus Status);

public sealed class CustomerNotificationService
{
    public void SendOrderUpdate(Order order)
    {
        Console.WriteLine($"[Customer] Order {order.Id} is {order.Status}.");
    }
}

public sealed class WarehouseNotificationService
{
    public void SendOrderUpdate(Order order)
    {
        Console.WriteLine($"[Warehouse] Order {order.Id} status is {order.Status}.");
    }
}

public sealed class ShippingNotificationService
{
    public void SendOrderUpdate(Order order)
    {
        Console.WriteLine($"[Shipping] Order {order.Id} status is {order.Status}.");
    }
}

public sealed class OrderService
{
    private readonly CustomerNotificationService _customer = new();
    private readonly WarehouseNotificationService _warehouse = new();
    private readonly ShippingNotificationService _shipping = new();

    public void ChangeStatus(Order order, OrderStatus newStatus)
    {
        var updatedOrder = order with { Status = newStatus };
        Console.WriteLine($"Order {updatedOrder.Id} changed to {updatedOrder.Status}.");

        _customer.SendOrderUpdate(updatedOrder);
        _warehouse.SendOrderUpdate(updatedOrder);
        _shipping.SendOrderUpdate(updatedOrder);
    }
}

public static class Program
{
    public static void Main()
    {
        var order = new Order("ORD-1001", OrderStatus.Pending);
        var orderService = new OrderService();

        Console.WriteLine("Without Observer:");
        orderService.ChangeStatus(order, OrderStatus.Confirmed);
        orderService.ChangeStatus(order, OrderStatus.Shipped);
    }
}
