namespace Structural.Proxy.WithPattern;

public interface IProductImage
{
    void Display();
}

public sealed class RemoteProductImage : IProductImage
{
    private readonly string _imageUrl;

    public RemoteProductImage(string imageUrl)
    {
        _imageUrl = imageUrl;
        Console.WriteLine($"Downloading image from {_imageUrl}...");
    }

    public void Display()
    {
        Console.WriteLine("Product image displayed.");
    }
}

public sealed class ProductImageProxy(Func<IProductImage> imageFactory) : IProductImage
{
    private IProductImage? _realImage;

    public void Display()
    {
        _realImage ??= imageFactory();
        _realImage.Display();
    }
}

public static class Program
{
    public static void Main()
    {
        IProductImage image = new ProductImageProxy(() => new RemoteProductImage("https://storage.example/products/keyboard.jpg"));
        Console.WriteLine("Listing created; remote image is not loaded yet.");
        image.Display();
        image.Display();
    }
}
