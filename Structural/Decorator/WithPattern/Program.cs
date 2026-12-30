namespace Structural.Decorator.WithPattern;

public interface IOrder
{
    decimal GetPrice();
    string GetDescription();
}

public sealed class BasicOrder(decimal price) : IOrder
{
    public decimal GetPrice() => price;
    public string GetDescription() => "Basic order";
}

public abstract class OrderDecorator : IOrder
{
    protected OrderDecorator(IOrder order) => WrappedOrder = order;
    protected IOrder WrappedOrder { get; }
    public abstract decimal GetPrice();
    public abstract string GetDescription();
}

public sealed class GiftWrapping : OrderDecorator
{
    public GiftWrapping(IOrder order) : base(order) { }
    public override decimal GetPrice() => WrappedOrder.GetPrice() + 5m;
    public override string GetDescription() => WrappedOrder.GetDescription() + ", gift wrapping";
}

public sealed class ExtendedWarranty : OrderDecorator
{
    public ExtendedWarranty(IOrder order) : base(order) { }
    public override decimal GetPrice() => WrappedOrder.GetPrice() + 20m;
    public override string GetDescription() => WrappedOrder.GetDescription() + ", extended warranty";
}

public sealed class ExpressDelivery : OrderDecorator
{
    public ExpressDelivery(IOrder order) : base(order) { }
    public override decimal GetPrice() => WrappedOrder.GetPrice() + 15m;
    public override string GetDescription() => WrappedOrder.GetDescription() + ", express delivery";
}

public static class Program
{
    public static void Main()
    {
        IOrder order = new ExtendedWarranty(new GiftWrapping(new BasicOrder(100m)));
        Console.WriteLine(FormattableString.Invariant($"{order.GetDescription()}: USD {order.GetPrice():0.00}"));
    }
}
