using SimpleLogisticsDemo.Contracts.Orders;
using SimpleLogisticsDemo.Domain.Entities;
using SimpleLogisticsDemo.Domain.Interfaces;

namespace SimpleLogisticsDemo.Application.Services;

public class OrderService(IOrderRepository repository) : IOrderService
{
    public async Task<OrderDto> CreateAsync(CreateOrderRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Description))
            throw new ArgumentException("Description is required", nameof(request.Description));
        if (string.IsNullOrWhiteSpace(request.DriverName))
            throw new ArgumentException("DriverName is required", nameof(request.DriverName));

        var order = new Order(Guid.NewGuid(), request.Description, request.DriverName);
        await repository.AddAsync(order, ct);
        return new OrderDto(order.Id, order.Description, order.DriverName, Map(order.Status));
    }

    public async Task<OrderDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var found = await repository.GetByIdAsync(id, ct);
        return found is null ? null : new OrderDto(found.Id, found.Description, found.DriverName, Map(found.Status));
    }

    public async Task<IReadOnlyList<OrderDto>> ListAsync(CancellationToken ct = default)
    {
        var list = await repository.ListAsync(ct);
        return list.Select(o => new OrderDto(o.Id, o.Description, o.DriverName, Map(o.Status))).ToList();
    }

    public async Task<bool> ChangeStatusAsync(Guid id, ChangeOrderStatusRequest request, CancellationToken ct = default)
    {
        var found = await repository.GetByIdAsync(id, ct);
        if (found is null) return false;
        found.ChangeStatus(Map(request.Status));
        await repository.UpdateAsync(found, ct);
        return true;
    }

    private static OrderStatusDto Map(OrderStatus status) => status switch
    {
        OrderStatus.Created => OrderStatusDto.Created,
        OrderStatus.Assigned => OrderStatusDto.Assigned,
        OrderStatus.InTransit => OrderStatusDto.InTransit,
        OrderStatus.Delivered => OrderStatusDto.Delivered,
        OrderStatus.Cancelled => OrderStatusDto.Cancelled,
        _ => OrderStatusDto.Created
    };

    private static OrderStatus Map(OrderStatusDto status) => status switch
    {
        OrderStatusDto.Created => OrderStatus.Created,
        OrderStatusDto.Assigned => OrderStatus.Assigned,
        OrderStatusDto.InTransit => OrderStatus.InTransit,
        OrderStatusDto.Delivered => OrderStatus.Delivered,
        OrderStatusDto.Cancelled => OrderStatus.Cancelled,
        _ => OrderStatus.Created
    };
}
