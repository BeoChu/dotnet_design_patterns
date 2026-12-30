namespace Behavioral.Mediator.WithoutPattern;

public sealed class PaymentService { public bool Charge(string orderId) { Console.WriteLine($"Payment charged for {orderId}."); return true; } }
public sealed class InventoryService { public bool Reserve(string orderId) { Console.WriteLine($"Inventory reserved for {orderId}."); return true; } }
public sealed class ShippingService { public void Ship(string orderId) => Console.WriteLine($"Shipment arranged for {orderId}."); }
public sealed class NotificationService { public void Notify(string orderId) => Console.WriteLine($"Customer notified for {orderId}."); }

public sealed class OrderService(PaymentService payment, InventoryService inventory, ShippingService shipping, NotificationService notification)
{
    public void PlaceOrder(string orderId)
    {
        if (!payment.Charge(orderId) || !inventory.Reserve(orderId)) return;
        shipping.Ship(orderId);
        notification.Notify(orderId);
    }
}

public static class Program
{
    public static void Main() => new OrderService(new PaymentService(), new InventoryService(), new ShippingService(), new NotificationService()).PlaceOrder("ORD-4002");
}
