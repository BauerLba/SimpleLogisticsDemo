namespace SimpleLogisticsDemo.Domain.Entities;

public class Order
{
    public Guid Id { get; private set; }
    public string Description { get; private set; }
    public OrderStatus Status { get; private set; }
    public string DriverName { get; private set; }

    private Order() { Description = string.Empty; DriverName = string.Empty; }

    public Order(Guid id, string description, string driverName)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required", nameof(description));
        if (string.IsNullOrWhiteSpace(driverName))
            throw new ArgumentException("DriverName is required", nameof(driverName));

        Id = id == Guid.Empty ? Guid.NewGuid() : id;
        Description = description.Trim();
        DriverName = driverName.Trim();
        Status = OrderStatus.Created;
    }

    public void ChangeStatus(OrderStatus newStatus)
    {
        Status = newStatus;
    }
}
