using System;
using FluentAssertions;
using SimpleLogisticsDemo.Domain.Entities;
using Xunit;

namespace SimpleLogisticsDemo.Tests.Domain;

public class OrderTests
{
    [Fact]
    public void Ctor_Should_Set_Properties_And_Default_Status()
    {
        // arrange
        var id = Guid.NewGuid();

        // act
        var order = new Order(id, "  Lieferung Paletten  ", "  Max Mustermann  ");

        // assert
        order.Id.Should().Be(id);
        order.Description.Should().Be("Lieferung Paletten");
        order.DriverName.Should().Be("Max Mustermann");
        order.Status.Should().Be(OrderStatus.Created);
    }

    [Fact]
    public void Ctor_Should_Generate_Id_When_Empty()
    {
        var order = new Order(Guid.Empty, "Boxen", "Erika");
        order.Id.Should().NotBe(Guid.Empty);
    }

    [Theory]
    [InlineData(null, "Driver")]
    [InlineData("", "Driver")]
    [InlineData("   ", "Driver")]
    public void Ctor_Should_Throw_When_Description_Invalid(string? description, string driver)
    {
        var act = () => new Order(Guid.NewGuid(), description!, driver);
        act.Should().Throw<ArgumentException>().WithParameterName("description");
    }

    [Theory]
    [InlineData("Desc", null)]
    [InlineData("Desc", "")]
    [InlineData("Desc", "   ")]
    public void Ctor_Should_Throw_When_Driver_Invalid(string desc, string? driver)
    {
        var act = () => new Order(Guid.NewGuid(), desc, driver!);
        act.Should().Throw<ArgumentException>().WithParameterName("driverName");
    }

    [Fact]
    public void ChangeStatus_Should_Update_Status()
    {
        var order = new Order(Guid.NewGuid(), "Desc", "Driver");
        order.ChangeStatus(OrderStatus.Delivered);
        order.Status.Should().Be(OrderStatus.Delivered);
    }
}
