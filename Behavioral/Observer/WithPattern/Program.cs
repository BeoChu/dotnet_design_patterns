namespace Observer.WithPattern;

public enum OrderStatus
{
    Pending,
    Confirmed,
    Shipped
}

public sealed record Order(string Id, OrderStatus Status);

public interface IOrderObserver
{
    void OnOrderStatusChanged(Order order);
}

public sealed class CustomerNotificationObserver : IOrderObserver
{
    public void OnOrderStatusChanged(Order order)
    {
        Console.WriteLine($"[Customer] Order {order.Id} is {order.Status}.");
    }
}

public sealed class WarehouseNotificationObserver : IOrderObserver
{
    public void OnOrderStatusChanged(Order order)
    {
        Console.WriteLine($"[Warehouse] Order {order.Id} status is {order.Status}.");
    }
}

public sealed class ShippingNotificationObserver : IOrderObserver
{
    public void OnOrderStatusChanged(Order order)
    {
        Console.WriteLine($"[Shipping] Order {order.Id} status is {order.Status}.");
    }
}

public sealed class OrderSubject
{
    private readonly List<IOrderObserver> _observers = [];

    public void Subscribe(IOrderObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);

        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    public void Unsubscribe(IOrderObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        _observers.Remove(observer);
    }

    public void ChangeStatus(Order order, OrderStatus newStatus)
    {
        ArgumentNullException.ThrowIfNull(order);

        var updatedOrder = order with { Status = newStatus };
        Console.WriteLine($"Order {updatedOrder.Id} changed to {updatedOrder.Status}.");

        // Use a snapshot so observers can subscribe or unsubscribe during notification.
        foreach (var observer in _observers.ToArray())
        {
            observer.OnOrderStatusChanged(updatedOrder);
        }
    }
}

public static class Program
{
    public static void Main()
    {
        var order = new Order("ORD-1001", OrderStatus.Pending);
        var orderSubject = new OrderSubject();

        var customer = new CustomerNotificationObserver();
        var warehouse = new WarehouseNotificationObserver();
        var shipping = new ShippingNotificationObserver();
        orderSubject.Subscribe(customer);
        orderSubject.Subscribe(warehouse);
        orderSubject.Subscribe(shipping);

        Console.WriteLine("With Observer:");
        orderSubject.ChangeStatus(order, OrderStatus.Confirmed);
        orderSubject.Unsubscribe(warehouse);
        orderSubject.ChangeStatus(order, OrderStatus.Shipped);
    }
}
