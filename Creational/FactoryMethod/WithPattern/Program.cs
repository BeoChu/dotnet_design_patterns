namespace Creational.FactoryMethod.WithPattern;

public sealed record PaymentRequest(decimal Amount, string Reference);

public interface IPaymentGateway
{
    string Authorize(PaymentRequest request);
}

public sealed class CreditCardGateway : IPaymentGateway
{
    public string Authorize(PaymentRequest request) => FormattableString.Invariant($"Credit card gateway authorized USD {request.Amount:0.00}.");
}

public sealed class PayPalGateway : IPaymentGateway
{
    public string Authorize(PaymentRequest request) => FormattableString.Invariant($"PayPal gateway authorized USD {request.Amount:0.00}.");
}

public sealed class BankTransferGateway : IPaymentGateway
{
    public string Authorize(PaymentRequest request) => FormattableString.Invariant($"Bank transfer gateway accepted USD {request.Amount:0.00}.");
}

public abstract class PaymentProcessor
{
    public void ProcessPayment(PaymentRequest request)
    {
        Console.WriteLine($"Processing payment for {request.Reference}.");
        var gateway = CreateGateway();
        Console.WriteLine(gateway.Authorize(request));
    }

    protected abstract IPaymentGateway CreateGateway();
}

public sealed class CheckoutApplication(PaymentProcessor paymentProcessor)
{
    public void CompletePayment(PaymentRequest request) => paymentProcessor.ProcessPayment(request);
}

public sealed class CreditCardPaymentProcessor : PaymentProcessor
{
    protected override IPaymentGateway CreateGateway() => new CreditCardGateway();
}

public sealed class PayPalPaymentProcessor : PaymentProcessor
{
    protected override IPaymentGateway CreateGateway() => new PayPalGateway();
}

public sealed class BankTransferPaymentProcessor : PaymentProcessor
{
    protected override IPaymentGateway CreateGateway() => new BankTransferGateway();
}

public static class Program
{
    public static void Main()
    {
        PaymentProcessor processor = new PayPalPaymentProcessor();
        var checkout = new CheckoutApplication(processor);
        checkout.CompletePayment(new PaymentRequest(129.99m, "ORD-2001"));
    }
}
