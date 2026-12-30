namespace Structural.Proxy.WithoutPattern;

public sealed class RemoteProductImage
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

public static class Program
{
    public static void Main()
    {
        Console.WriteLine("Listing created; image is loaded immediately.");
        var image = new RemoteProductImage("https://storage.example/products/keyboard.jpg");
        image.Display();
    }
}
