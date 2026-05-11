using MiniAspire.CatalogApi.Models;

namespace MiniAspire.CatalogApi.Data;

public class ProductRepository
{
    private readonly List<Product> _products =
    [
        new(1, "Laptop", 1299.99m, 8),
        new(2, "Keyboard", 89.99m, 20),
        new(3, "Mouse", 49.99m, 35),
        new(4, "Monitor", 249.99m, 12)
    ];

    public IEnumerable<Product> GetAll()
    {
        return _products;
    }

    public Product? GetById(int id)
    {
        return _products.FirstOrDefault(p => p.Id == id);
    }

    public IEnumerable<Product> GetAvailable()
    {
        return _products.Where(p => p.Stock > 0);
    }
}