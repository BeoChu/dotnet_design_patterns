namespace Creational.FactoryMethod.WithoutPattern;

public enum PaymentMethod
{
    CreditCard,
    PayPal,
    BankTransfer
}

public sealed record PaymentRequest(decimal Amount, string Reference);

public sealed class CheckoutService
{
    public void Checkout(PaymentMethod method, PaymentRequest request)
    {
        Console.WriteLine(FormattableString.Invariant($"Processing USD {request.Amount:0.00} for {request.Reference}."));

        switch (method)
        {
            case PaymentMethod.CreditCard:
                Console.WriteLine("Credit card gateway authorized the payment.");
                break;
            case PaymentMethod.PayPal:
                Console.WriteLine("PayPal gateway authorized the payment.");
                break;
            case PaymentMethod.BankTransfer:
                Console.WriteLine("Bank transfer gateway accepted the payment.");
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(method), method, "Unsupported payment method.");
        }
    }
}

public static class Program
{
    public static void Main()
    {
        var checkout = new CheckoutService();
        checkout.Checkout(PaymentMethod.PayPal, new PaymentRequest(129.99m, "ORD-2001"));
    }
}
