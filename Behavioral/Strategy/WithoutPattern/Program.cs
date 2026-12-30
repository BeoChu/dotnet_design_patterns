namespace Behavioral.Strategy.WithoutPattern;

public sealed class ShippingCalculator
{
    public decimal Calculate(string method, decimal weightKg) => method switch
    {
        "standard" => 5m + weightKg * 1m,
        "express" => 12m + weightKg * 2m,
        "same-day" => 25m + weightKg * 3m,
        _ => throw new ArgumentException("Unknown shipping method.", nameof(method))
    };
}

public static class Program
{
    public static void Main() => Console.WriteLine(FormattableString.Invariant($"Express shipping: USD {new ShippingCalculator().Calculate("express", 2m):0.00}"));
}
