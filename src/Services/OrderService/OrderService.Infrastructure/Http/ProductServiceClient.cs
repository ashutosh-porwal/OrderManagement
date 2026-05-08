using System.Net.Http.Json;
using OrderService.Application.DTOs;
using OrderService.Application.Interfaces;

namespace OrderService.Infrastructure.Http;

public class ProductServiceClient : IProductServiceClient
{
    private readonly HttpClient _http;

    public ProductServiceClient(HttpClient http) => _http = http;

    public async Task<ProductStockDto> GetProductAsync(Guid productId, CancellationToken ct = default)
    {
        var response = await _http.GetAsync($"api/products/{productId}", ct);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            throw new HttpRequestException($"Product '{productId}' not found in ProductService.", null, System.Net.HttpStatusCode.NotFound);

        response.EnsureSuccessStatusCode();

        var product = await response.Content.ReadFromJsonAsync<ProductStockDto>(ct)
            ?? throw new InvalidOperationException($"Failed to deserialize product '{productId}' response.");

        return product;
    }
}
