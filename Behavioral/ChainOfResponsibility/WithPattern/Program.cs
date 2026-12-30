namespace Behavioral.ChainOfResponsibility.WithPattern;

public sealed record OrderRequest(string OrderId, int Quantity, decimal Amount, bool PaymentVerified, int AvailableInventory, bool IsFraudulent);

public abstract class OrderHandler
{
    private OrderHandler? _next;
    public OrderHandler SetNext(OrderHandler next) { _next = next; return next; }
    public abstract bool Handle(OrderRequest order);
    protected bool Pass(OrderRequest order) => _next?.Handle(order) ?? Approve(order);
    protected static bool Approve(OrderRequest order) { Console.WriteLine("Order approved."); return true; }
    protected static bool Reject(string reason) { Console.WriteLine($"Rejected: {reason}"); return false; }
}

public sealed class OrderValidationHandler : OrderHandler
{
    public override bool Handle(OrderRequest order)
    {
        Console.WriteLine($"Validating order {order.OrderId}.");
        if (order.Quantity <= 0) return Reject("Order quantity must be positive.");
        Console.WriteLine("Order validation passed.");
        return Pass(order);
    }
}

public sealed class PaymentVerificationHandler : OrderHandler
{
    public override bool Handle(OrderRequest order)
    {
        if (!order.PaymentVerified) return Reject("Payment verification failed.");
        Console.WriteLine("Payment verification passed.");
        return Pass(order);
    }
}

public sealed class InventoryCheckHandler : OrderHandler
{
    public override bool Handle(OrderRequest order)
    {
        if (order.AvailableInventory < order.Quantity) return Reject("Insufficient inventory.");
        Console.WriteLine("Inventory check passed.");
        return Pass(order);
    }
}

public sealed class FraudDetectionHandler : OrderHandler
{
    public override bool Handle(OrderRequest order)
    {
        if (order.IsFraudulent) return Reject("Fraud check rejected the order.");
        Console.WriteLine("Fraud check passed.");
        return Pass(order);
    }
}

public static class Program
{
    public static void Main()
    {
        var validation = new OrderValidationHandler();
        validation.SetNext(new PaymentVerificationHandler())
            .SetNext(new InventoryCheckHandler())
            .SetNext(new FraudDetectionHandler());
        validation.Handle(new OrderRequest("ORD-4001", 2, 80m, true, 5, false));
        Console.WriteLine("Second request:");
        validation.Handle(new OrderRequest("ORD-4002", 3, 120m, true, 1, false));
    }
}
