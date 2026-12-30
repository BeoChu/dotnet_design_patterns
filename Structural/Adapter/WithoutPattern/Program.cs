namespace Structural.Adapter.WithoutPattern;

public sealed record Payment(string OrderId, decimal Amount);

public sealed class CardGateway
{
    public void Charge(string orderId, decimal amount) => Console.WriteLine(FormattableString.Invariant($"Card charged USD {amount:0.00} for {orderId}."));
}

public sealed class PayPalSdk
{
    public void MakePayment(string invoice, decimal amountInCents) => Console.WriteLine($"PayPal paid {amountInCents} cents for {invoice}.");
}

public sealed class CheckoutService
{
    private readonly CardGateway _card = new();
    private readonly PayPalSdk _paypal = new();

    public void PayByCard(Payment payment) => _card.Charge(payment.OrderId, payment.Amount);
    public void PayByPayPal(Payment payment) => _paypal.MakePayment(payment.OrderId, decimal.Round(payment.Amount * 100m, 0));
}

public static class Program
{
    public static void Main()
    {
        var checkout = new CheckoutService();
        var payment = new Payment("ORD-3001", 49.99m);
        checkout.PayByPayPal(payment);
    }
}
