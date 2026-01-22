using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using SimpleLogisticsDemo.Contracts.Orders;
using SimpleLogisticsDemo.Application.Services;
using SimpleLogisticsDemo.Infrastructure.Repositories;
using Xunit;
using DomainStatus = SimpleLogisticsDemo.Domain.Entities.OrderStatus;

namespace SimpleLogisticsDemo.Tests.Application;

public class OrderServiceTests
{
    private static OrderService CreateService(out InMemoryOrderRepository repo)
    {
        repo = new InMemoryOrderRepository();
        return new OrderService(repo);
    }

    [Fact]
    public async Task CreateAsync_Should_Create_Order_With_Default_Status()
    {
        var service = CreateService(out var repo);

        var dto = await service.CreateAsync(new CreateOrderRequest("Testauftrag", "Anna"));

        dto.Id.Should().NotBe(Guid.Empty);
        dto.Description.Should().Be("Testauftrag");
        dto.DriverName.Should().Be("Anna");
        dto.Status.Should().Be(OrderStatusDto.Created);

        var fromRepo = await repo.GetByIdAsync(dto.Id);
        fromRepo.Should().NotBeNull();
        fromRepo!.Status.Should().Be(DomainStatus.Created);
    }

    [Theory]
    [InlineData(null, "Driver")]
    [InlineData("", "Driver")]
    [InlineData("   ", "Driver")]
    public async Task CreateAsync_Should_Throw_For_Invalid_Description(string? description, string driver)
    {
        var service = CreateService(out _);

        var act = async () => await service.CreateAsync(new CreateOrderRequest(description!, driver));
        var ex = await Assert.ThrowsAsync<ArgumentException>(act);
        ex.ParamName.Should().Be("Description");
    }

    [Theory]
    [InlineData("Desc", null)]
    [InlineData("Desc", "")]
    [InlineData("Desc", "   ")]
    public async Task CreateAsync_Should_Throw_For_Invalid_Driver(string description, string? driver)
    {
        var service = CreateService(out _);

        var act = async () => await service.CreateAsync(new CreateOrderRequest(description, driver!));
        var ex = await Assert.ThrowsAsync<ArgumentException>(act);
        ex.ParamName.Should().Be("DriverName");
    }

    [Fact]
    public async Task GetByIdAsync_Should_Return_Null_When_Not_Found()
    {
        var service = CreateService(out _);
        var result = await service.GetByIdAsync(Guid.NewGuid());
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByIdAsync_Should_Return_Order_When_Found()
    {
        var service = CreateService(out var repo);
        var created = await service.CreateAsync(new CreateOrderRequest("A", "B"));

        var loaded = await service.GetByIdAsync(created.Id);
        loaded.Should().NotBeNull();
        loaded!.Id.Should().Be(created.Id);
    }

    [Fact]
    public async Task ListAsync_Should_Return_All()
    {
        var service = CreateService(out _);
        for (int i = 0; i < 3; i++)
            await service.CreateAsync(new CreateOrderRequest($"O{i}", $"D{i}"));

        var list = await service.ListAsync();
        list.Should().HaveCount(3);
        list.Select(o => o.Description).Should().BeEquivalentTo(new[] {"O0","O1","O2"});
    }

    [Fact]
    public async Task ChangeStatusAsync_Should_Update_Status_And_Return_True()
    {
        var service = CreateService(out var repo);
        var created = await service.CreateAsync(new CreateOrderRequest("O", "D"));

        var ok = await service.ChangeStatusAsync(created.Id, new ChangeOrderStatusRequest(OrderStatusDto.InTransit));
        ok.Should().BeTrue();

        var fromRepo = await repo.GetByIdAsync(created.Id);
        fromRepo!.Status.Should().Be(SimpleLogisticsDemo.Domain.Entities.OrderStatus.InTransit);
    }

    [Fact]
    public async Task ChangeStatusAsync_Should_Return_False_When_NotFound()
    {
        var service = CreateService(out _);
        var ok = await service.ChangeStatusAsync(Guid.NewGuid(), new ChangeOrderStatusRequest(OrderStatusDto.Cancelled));
        ok.Should().BeFalse();
    }
}
