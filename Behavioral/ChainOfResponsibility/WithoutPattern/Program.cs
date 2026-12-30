namespace Behavioral.ChainOfResponsibility.WithoutPattern;

public sealed record OrderRequest(string OrderId, int Quantity, decimal Amount, bool PaymentVerified, int AvailableInventory, bool IsFraudulent);

public sealed class OrderApprovalService
{
    public bool Approve(OrderRequest order)
    {
        Console.WriteLine($"Validating order {order.OrderId}.");
        if (order.Quantity <= 0) return Reject("Order quantity must be positive.");
        Console.WriteLine("Order validation passed.");
        if (!order.PaymentVerified) return Reject("Payment verification failed.");
        Console.WriteLine("Payment verification passed.");
        if (order.AvailableInventory < order.Quantity) return Reject("Insufficient inventory.");
        Console.WriteLine("Inventory check passed.");
        if (order.IsFraudulent) return Reject("Fraud check rejected the order.");
        Console.WriteLine("Fraud check passed.");
        Console.WriteLine("Order approved.");
        return true;
    }

    private static bool Reject(string reason) { Console.WriteLine($"Rejected: {reason}"); return false; }
}

public static class Program
{
    public static void Main()
    {
        var approvals = new OrderApprovalService();
        approvals.Approve(new OrderRequest("ORD-4001", 2, 80m, true, 5, false));
        Console.WriteLine("Second request:");
        approvals.Approve(new OrderRequest("ORD-4002", 3, 120m, true, 1, false));
    }
}
