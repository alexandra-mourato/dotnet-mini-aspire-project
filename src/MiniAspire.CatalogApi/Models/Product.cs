namespace MiniAspire.CatalogApi.Models;

public record Product(
    int Id,
    string Name,
    decimal Price,
    int Stock
);