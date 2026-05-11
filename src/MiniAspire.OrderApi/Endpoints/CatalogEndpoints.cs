using MiniAspire.OrderApi.Models;

namespace MiniAspire.OrderApi.Endpoints;

public static class CatalogEndpoints
{
    public static IEndpointRouteBuilder MapCatalogEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/catalog", GetCatalog)
            .WithName(nameof(GetCatalog));

        return app;
    }

    private static async Task<IResult> GetCatalog(IHttpClientFactory httpClientFactory)
    {
        var client = httpClientFactory.CreateClient("catalog-api");
        var products = await client.GetFromJsonAsync<List<Product>>("/products");

        return Results.Ok(products);
    }
}