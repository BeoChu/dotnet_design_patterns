namespace Structural.Adapter.WithPattern;

public sealed record Payment(string OrderId, decimal Amount);

public interface IPaymentGateway
{
    void Pay(Payment payment);
}

public sealed class CardGateway
{
    public void Charge(string orderId, decimal amount) => Console.WriteLine(FormattableString.Invariant($"Card charged USD {amount:0.00} for {orderId}."));
}

public sealed class PayPalSdk
{
    public void MakePayment(string invoice, decimal amountInCents) => Console.WriteLine($"PayPal paid {amountInCents:0} cents for {invoice}.");
}

public sealed class CardGatewayAdapter(CardGateway gateway) : IPaymentGateway
{
    public void Pay(Payment payment) => gateway.Charge(payment.OrderId, payment.Amount);
}

public sealed class PayPalGatewayAdapter(PayPalSdk sdk) : IPaymentGateway
{
    public void Pay(Payment payment) => sdk.MakePayment(payment.OrderId, decimal.Round(payment.Amount * 100m, 0));
}

public sealed class CheckoutService(IPaymentGateway paymentGateway)
{
    public void Checkout(Payment payment) => paymentGateway.Pay(payment);
}

public static class Program
{
    public static void Main()
    {
        var payment = new Payment("ORD-3001", 49.99m);
        IPaymentGateway gateway = new PayPalGatewayAdapter(new PayPalSdk());
        new CheckoutService(gateway).Checkout(payment);
    }
}
