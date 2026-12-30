namespace Behavioral.State.WithPattern;

public interface IOrderState
{
    string Name { get; }
    void Pay(Order order);
    void Ship(Order order);
    void Deliver(Order order);
    void Cancel(Order order);
}

public abstract class OrderState : IOrderState
{
    public abstract string Name { get; }
    public virtual void Pay(Order order) => Reject("pay");
    public virtual void Ship(Order order) => Reject("ship");
    public virtual void Deliver(Order order) => Reject("deliver");
    public virtual void Cancel(Order order) => Reject("cancel");
    private void Reject(string operation) => Console.WriteLine($"Cannot {operation} when {Name}.");
}

public sealed class PendingState : OrderState
{
    public override string Name => "Pending";
    public override void Pay(Order order) { order.TransitionTo(new PaidState()); Console.WriteLine("Order paid."); }
    public override void Cancel(Order order) { order.TransitionTo(new CancelledState()); Console.WriteLine("Order cancelled."); }
}

public sealed class PaidState : OrderState
{
    public override string Name => "Paid";
    public override void Ship(Order order) { order.TransitionTo(new ShippedState()); Console.WriteLine("Order shipped."); }
    public override void Cancel(Order order) { order.TransitionTo(new CancelledState()); Console.WriteLine("Order cancelled."); }
}

public sealed class ShippedState : OrderState
{
    public override string Name => "Shipped";
    public override void Deliver(Order order) { order.TransitionTo(new DeliveredState()); Console.WriteLine("Order delivered."); }
}

public sealed class DeliveredState : OrderState { public override string Name => "Delivered"; }
public sealed class CancelledState : OrderState { public override string Name => "Cancelled"; }

public sealed class Order
{
    private IOrderState _state = new PendingState();
    public string Status => _state.Name;
    internal void TransitionTo(IOrderState state) => _state = state;
    public void Pay() => _state.Pay(this);
    public void Ship() => _state.Ship(this);
    public void Deliver() => _state.Deliver(this);
    public void Cancel() => _state.Cancel(this);
}

public static class Program
{
    public static void Main()
    {
        var order = new Order();
        order.Pay(); order.Ship(); order.Deliver(); order.Cancel();
    }
}
