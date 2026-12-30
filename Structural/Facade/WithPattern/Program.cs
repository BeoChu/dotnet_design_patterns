namespace Structural.Facade.WithPattern;

public sealed class InventoryService
{
    public bool Reserve(string sku, int quantity) { Console.WriteLine($"Reserved {quantity} x {sku}."); return true; }
}

public sealed class PaymentService
{
    public bool Charge(string orderId, decimal amount) { Console.WriteLine(FormattableString.Invariant($"Charged USD {amount:0.00} for {orderId}.")); return true; }
}

public sealed class ShippingService
{
    public string CreateShipment(string orderId) { Console.WriteLine($"Shipment created for {orderId}."); return "SHIP-1"; }
}

public sealed class NotificationService
{
    public void SendConfirmation(string orderId, string shipmentId) => Console.WriteLine($"Confirmation sent for {orderId} ({shipmentId}).");
}

public sealed class CheckoutFacade(
    InventoryService inventory,
    PaymentService payment,
    ShippingService shipping,
    NotificationService notification)
{
    public bool Checkout(string orderId, string sku, int quantity, decimal amount)
    {
        if (!inventory.Reserve(sku, quantity) || !payment.Charge(orderId, amount))
            return false;

        var shipmentId = shipping.CreateShipment(orderId);
        notification.SendConfirmation(orderId, shipmentId);
        return true;
    }
}

public static class Program
{
    public static void Main()
    {
        var facade = new CheckoutFacade(new InventoryService(), new PaymentService(), new ShippingService(), new NotificationService());
        facade.Checkout("ORD-3003", "MOUSE-01", 2, 50m);
    }
}
