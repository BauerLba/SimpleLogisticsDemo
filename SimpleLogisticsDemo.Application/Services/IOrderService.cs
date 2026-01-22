using SimpleLogisticsDemo.Contracts.Orders;

namespace SimpleLogisticsDemo.Application.Services;

public interface IOrderService
{
    Task<OrderDto> CreateAsync(CreateOrderRequest request, CancellationToken ct = default);
    Task<OrderDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<OrderDto>> ListAsync(CancellationToken ct = default);
    Task<bool> ChangeStatusAsync(Guid id, ChangeOrderStatusRequest request, CancellationToken ct = default);
}
