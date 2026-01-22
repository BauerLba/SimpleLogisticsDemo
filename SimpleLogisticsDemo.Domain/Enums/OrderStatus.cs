namespace SimpleLogisticsDemo.Domain.Entities;

public enum OrderStatus
{
    Created = 0,
    Assigned = 1,
    InTransit = 2,
    Delivered = 3,
    Cancelled = 4
}
