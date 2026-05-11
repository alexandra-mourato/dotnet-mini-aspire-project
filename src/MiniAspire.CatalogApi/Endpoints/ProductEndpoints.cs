using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using MiniAspire.CatalogApi.Data;
using MiniAspire.CatalogApi.Models;

namespace MiniAspire.CatalogApi.Endpoints;

public static class ProductEndpoints
{
    private const string AllProductsCacheKey = "products:all";
    
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/products", GetProducts)
            .WithName(nameof(GetProducts));

        app.MapGet("/products/{id:int}", GetProductById)
            .WithName(nameof(GetProductById));

        app.MapGet("/products/available", (ProductRepository repository) => Results.Ok((object?)repository.GetAvailable()))
        .WithName("GetAvailableProducts");

        return app;
    }
    
    private static async Task<IResult> GetProducts (ProductRepository repository, IDistributedCache cache)
    {
        var cachedProducts = await cache.GetStringAsync(AllProductsCacheKey);

        if (cachedProducts is not null)
        {
            var productsFromCache = JsonSerializer.Deserialize<List<Product>>(cachedProducts);

            return Results.Ok(productsFromCache);
        }

        var products = repository.GetAll().ToList();

        await cache.SetStringAsync(
            AllProductsCacheKey,
            JsonSerializer.Serialize(products),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
            });

        return Results.Ok(products);
    }
    
    private static async Task<IResult> GetProductById (
        int id,
        ProductRepository repository,
        IDistributedCache cache)
    {
        var cacheKey = $"products:{id}";

        var cachedProduct = await cache.GetStringAsync(cacheKey);

        if (cachedProduct is not null)
        {
            var productFromCache = JsonSerializer.Deserialize<Product>(cachedProduct);

            return productFromCache is null
                ? Results.NotFound($"Product {id} not found")
                : Results.Ok(productFromCache);
        }

        var product = repository.GetById(id);

        if (product is null)
            return Results.NotFound($"Product {id} not found");

        await cache.SetStringAsync(
            cacheKey,
            JsonSerializer.Serialize(product),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
            });

        return Results.Ok(product);
    }
}