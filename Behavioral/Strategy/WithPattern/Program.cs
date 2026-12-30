namespace Behavioral.Strategy.WithPattern;

public interface IShippingStrategy { decimal CalculateCost(decimal weightKg); }
public sealed class StandardShipping : IShippingStrategy { public decimal CalculateCost(decimal weightKg) => 5m + weightKg; }
public sealed class ExpressShipping : IShippingStrategy { public decimal CalculateCost(decimal weightKg) => 12m + weightKg * 2m; }
public sealed class SameDayShipping : IShippingStrategy { public decimal CalculateCost(decimal weightKg) => 25m + weightKg * 3m; }

public sealed class ShippingCostCalculator(IShippingStrategy strategy)
{
    private IShippingStrategy _strategy = strategy;
    public void SelectStrategy(IShippingStrategy strategy) => _strategy = strategy;
    public decimal Calculate(decimal weightKg) => _strategy.CalculateCost(weightKg);
}

public static class Program
{
    public static void Main()
    {
        var calculator = new ShippingCostCalculator(new StandardShipping());
        calculator.SelectStrategy(new ExpressShipping());
        Console.WriteLine(FormattableString.Invariant($"Express shipping: USD {calculator.Calculate(2m):0.00}"));
    }
}
