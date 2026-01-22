using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using SimpleLogisticsDemo.Domain.Entities;
using SimpleLogisticsDemo.Infrastructure.Repositories;
using Xunit;

namespace SimpleLogisticsDemo.Tests.Infrastructure;

public class InMemoryOrderRepositoryTests
{
    [Fact]
    public async Task Add_And_GetById_Should_Work()
    {
        var repo = new InMemoryOrderRepository();
        var order = new Order(Guid.NewGuid(), "Desc", "Driver");

        await repo.AddAsync(order);
        var loaded = await repo.GetByIdAsync(order.Id);

        loaded.Should().NotBeNull();
        loaded!.Id.Should().Be(order.Id);
        loaded.Description.Should().Be("Desc");
        loaded.DriverName.Should().Be("Driver");
    }

    [Fact]
    public async Task ListAsync_Should_Return_Ordered_By_Id()
    {
        var repo = new InMemoryOrderRepository();
        var o1 = new Order(Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "A", "D");
        var o2 = new Order(Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "B", "D");
        var o0 = new Order(Guid.Parse("00000000-0000-0000-0000-000000000000"), "Z", "D");

        await repo.AddAsync(o1);
        await repo.AddAsync(o2);
        await repo.AddAsync(o0);

        var list = await repo.ListAsync();
        list.Select(x => x.Id).Should().BeInAscendingOrder();
    }

    [Fact]
    public async Task UpdateAsync_Should_Replace_State()
    {
        var repo = new InMemoryOrderRepository();
        var order = new Order(Guid.NewGuid(), "A", "D");
        await repo.AddAsync(order);

        order.ChangeStatus(OrderStatus.Delivered);
        await repo.UpdateAsync(order);

        var loaded = await repo.GetByIdAsync(order.Id);
        loaded!.Status.Should().Be(OrderStatus.Delivered);
    }
}
