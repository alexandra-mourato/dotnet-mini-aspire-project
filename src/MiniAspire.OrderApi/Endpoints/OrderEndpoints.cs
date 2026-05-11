using System.Text.Json;
using Confluent.Kafka;
using MiniAspire.OrderApi.Models;

namespace MiniAspire.OrderApi.Endpoints;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/orders", CreateOrderAsync)
        .WithName(nameof(CreateOrderAsync));

        app.MapGet("/orders", GetOrders)
        .WithName(nameof(GetOrders));

        return app;
    }

    private static async Task<IResult> CreateOrderAsync(
        CreateOrderRequest request,
        IHttpClientFactory httpClientFactory,
        IProducer<Null, string> producer,
        List<Order> orders)
    {
        var client = httpClientFactory.CreateClient("catalog-api");
        var product = await client.GetFromJsonAsync<Product>($"/products/{request.ProductId}");

        if (product is null)
            return Results.NotFound($"Product {request.ProductId} not found");

        if (request.Quantity <= 0)
            return Results.BadRequest("Quantity must be greater than zero.");

        if (request.Quantity > product.Stock)
            return Results.BadRequest($"Not enough stock. Available: {product.Stock}");

        var order = new Order(
            Id: orders.Count + 1,
            ProductId: product.Id,
            ProductName: product.Name,
            Quantity: request.Quantity,
            UnitPrice: product.Price,
            Total: product.Price * request.Quantity,
            CreatedAt: DateTimeOffset.UtcNow
        );

        orders.Add(order);

        var eventMessage = JsonSerializer.Serialize(new
        {
            eventType = "OrderCreated",
            order.Id,
            order.ProductId,
            order.ProductName,
            order.Quantity,
            order.Total,
            order.CreatedAt
        });

        var deliveryResult = await producer.ProduceAsync("orders", new Message<Null, string>
        {
            Value = eventMessage
        });

        return Results.Created($"/orders/{order.Id}", new
        {
            order,
            kafkaTopic = deliveryResult.Topic,
            kafkaPartition = deliveryResult.Partition.Value,
            kafkaOffset = deliveryResult.Offset.Value,
            eventPublished = true
        });
    }

    private static IResult GetOrders(List<Order> orders)
    {
        return Results.Ok((object?)orders);
    }
}