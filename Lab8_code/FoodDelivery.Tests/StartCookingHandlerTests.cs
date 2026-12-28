using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Features.Orders;
using FoodDelivery.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Tests;

public class StartCookingHandlerTests : IDisposable
{
    private readonly TestDb _db = new();

    public void Dispose() => _db.Dispose();

    private StartCookingHandler CreateHandler() =>
        new(_db.Context, TestData.CurrentUser(1, RoleNames.Staff));

    private async Task<Order> ArrangeOrderAsync(decimal price, decimal minOrderAmount)
    {
        var restaurant = TestData.AddRestaurant(_db.Context, minOrderAmount);
        var dish = TestData.AddDish(_db.Context, restaurant, price);
        var order = TestData.AddOrder(_db.Context, TestData.AddCustomer(_db.Context));
        order.Items.Add(new OrderItem { Dish = dish, Quantity = 2, UnitPrice = price });
        await _db.Context.SaveChangesAsync();
        return order;
    }

    [Fact]
    public async Task Handle_EnoughTotal_ChangesStatusToCooking()
    {
        var order = await ArrangeOrderAsync(price: 100, minOrderAmount: 200);

        await CreateHandler().Handle(new StartCookingCommand(order.Id), CancellationToken.None);

        _db.Context.ChangeTracker.Clear();
        var saved = await _db.Context.Orders.SingleAsync();
        Assert.Equal(OrderStatus.Cooking, saved.Status);
    }

    [Fact]
    public async Task Handle_OrderNotFound_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            CreateHandler().Handle(new StartCookingCommand(999), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_TotalBelowMinimum_ThrowsBusinessRule()
    {
        var order = await ArrangeOrderAsync(price: 100, minOrderAmount: 500);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            CreateHandler().Handle(new StartCookingCommand(order.Id), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_EmptyOrder_ThrowsBusinessRule()
    {
        var order = TestData.AddOrder(_db.Context, TestData.AddCustomer(_db.Context));
        await _db.Context.SaveChangesAsync();

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            CreateHandler().Handle(new StartCookingCommand(order.Id), CancellationToken.None));
    }
}
