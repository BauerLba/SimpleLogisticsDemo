using System.Net.Http.Json;
using SimpleLogisticsDemo.Contracts.Orders;

namespace SimpleLogisticsDemo.Services;

public class OrdersApiClient
{
    private readonly HttpClient _http;

    public OrdersApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<OrderDto>> GetAllAsync(CancellationToken ct = default)
        => await _http.GetFromJsonAsync<List<OrderDto>>("api/orders", ct) ?? new List<OrderDto>();

    public async Task<OrderDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _http.GetFromJsonAsync<OrderDto>($"api/orders/{id}", ct);

    public async Task<OrderDto?> CreateAsync(CreateOrderRequest request, CancellationToken ct = default)
    {
        var response = await _http.PostAsJsonAsync("api/orders", request, ct);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<OrderDto>(cancellationToken: ct);
    }

    public async Task<bool> ChangeStatusAsync(Guid id, ChangeOrderStatusRequest request, CancellationToken ct = default)
    {
        var response = await _http.PutAsJsonAsync($"api/orders/{id}/status", request, ct);
        return response.IsSuccessStatusCode;
    }
}
