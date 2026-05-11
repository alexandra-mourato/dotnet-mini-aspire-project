namespace MiniAspire.OrderApi.Models;

public record Order(
    int Id,
    int ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal Total,
    DateTimeOffset CreatedAt
);