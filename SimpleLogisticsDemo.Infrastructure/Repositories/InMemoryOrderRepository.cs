using System.Collections.Concurrent;
using SimpleLogisticsDemo.Domain.Entities;
using SimpleLogisticsDemo.Domain.Interfaces;

namespace SimpleLogisticsDemo.Infrastructure.Repositories;

public class InMemoryOrderRepository : IOrderRepository
{
    private readonly ConcurrentDictionary<Guid, Order> _store = new();

    public Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _store.TryGetValue(id, out var order);
        return Task.FromResult(order);
    }

    public Task<IReadOnlyList<Order>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Order> list = _store.Values.OrderBy(o => o.Id).ToList();
        return Task.FromResult(list);
    }

    public Task AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        _store[order.Id] = order;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Order order, CancellationToken cancellationToken = default)
    {
        _store[order.Id] = order;
        return Task.CompletedTask;
    }
}
