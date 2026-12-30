namespace Behavioral.Mediator.WithPattern;

public interface IOrderMediator
{
    bool PlaceOrder(string orderId);
}

public sealed class PaymentService { public bool Charge(string orderId) { Console.WriteLine($"Payment charged for {orderId}."); return true; } }
public sealed class InventoryService { public bool Reserve(string orderId) { Console.WriteLine($"Inventory reserved for {orderId}."); return true; } }
public sealed class ShippingService { public void Ship(string orderId) => Console.WriteLine($"Shipment arranged for {orderId}."); }
public sealed class NotificationService { public void Notify(string orderId) => Console.WriteLine($"Customer notified for {orderId}."); }

public sealed class OrderMediator(PaymentService payment, InventoryService inventory, ShippingService shipping, NotificationService notification) : IOrderMediator
{
    public bool PlaceOrder(string orderId)
    {
        if (!payment.Charge(orderId) || !inventory.Reserve(orderId)) return false;
        shipping.Ship(orderId);
        notification.Notify(orderId);
        return true;
    }
}

public sealed class OrderService(IOrderMediator mediator)
{
    public void PlaceOrder(string orderId) => mediator.PlaceOrder(orderId);
}

public static class Program
{
    public static void Main()
    {
        IOrderMediator mediator = new OrderMediator(new PaymentService(), new InventoryService(), new ShippingService(), new NotificationService());
        new OrderService(mediator).PlaceOrder("ORD-4002");
    }
}
