namespace Structural.Facade.WithoutPattern;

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

public static class Program
{
    public static void Main()
    {
        var inventory = new InventoryService();
        var payment = new PaymentService();
        var shipping = new ShippingService();
        var notification = new NotificationService();
        const string orderId = "ORD-3003";

        if (inventory.Reserve("MOUSE-01", 2) && payment.Charge(orderId, 50m))
        {
            var shipmentId = shipping.CreateShipment(orderId);
            notification.SendConfirmation(orderId, shipmentId);
        }
    }
}
