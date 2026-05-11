using System.ComponentModel;

namespace MiniAspire.OrderApi.Models;

public record CreateOrderRequest(
    [property: DefaultValue(1)] int ProductId,
    [property: DefaultValue(2)] int Quantity
);