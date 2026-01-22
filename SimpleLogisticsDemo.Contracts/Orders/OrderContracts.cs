namespace SimpleLogisticsDemo.Contracts.Orders;

public enum OrderStatusDto
{
    Created = 0,
    Assigned = 1,
    InTransit = 2,
    Delivered = 3,
    Cancelled = 4
}

public record CreateOrderRequest(string Description, string DriverName);

public record ChangeOrderStatusRequest(OrderStatusDto Status);

public record OrderDto(Guid Id, string Description, string DriverName, OrderStatusDto Status);
