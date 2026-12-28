using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.BLL.Features.Orders;
using FoodDelivery.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Tests;

public class AddOrderItemHandlerTests : IDisposable
{
    private readonly TestDb _db = new(); // нова база для кожного тесту

    public void Dispose() => _db.Dispose();

    private AddOrderItemHandler CreateHandler(int userId = 10, string role = RoleNames.Customer) =>
        new(_db.Context, TestData.CurrentUser(userId, role));

    [Fact]
    public async Task Handle_SameRestaurant_AddsItem()
    {
        // Arrange
        var dish = TestData.AddDish(_db.Context, TestData.AddRestaurant(_db.Context), price: 150);
        var order = TestData.AddOrder(_db.Context, TestData.AddCustomer(_db.Context, userId: 10));
        await _db.Context.SaveChangesAsync();

        // Act
        var result = await CreateHandler().Handle(
            new AddOrderItemCommand(order.Id, new AddOrderItemDto(dish.Id, 2)), CancellationToken.None);

        // Assert — читаємо з бази, а не з відстежених об'єктів
        _db.Context.ChangeTracker.Clear();
        var saved = await _db.Context.OrderItems.SingleAsync();
        Assert.Equal(result.Id, saved.Id);
        Assert.Equal(order.Id, saved.OrderId);
        Assert.Equal(2, saved.Quantity);
        Assert.Equal(150, saved.UnitPrice);
    }

    [Fact]
    public async Task Handle_OrderNotFound_ThrowsNotFound()
    {
        var dish = TestData.AddDish(_db.Context, TestData.AddRestaurant(_db.Context));
        await _db.Context.SaveChangesAsync();

        await Assert.ThrowsAsync<NotFoundException>(() => CreateHandler(1, RoleNames.Staff).Handle(
            new AddOrderItemCommand(999, new AddOrderItemDto(dish.Id, 1)), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_DishFromOtherRestaurant_ThrowsBusinessRule()
    {
        var first = TestData.AddDish(_db.Context, TestData.AddRestaurant(_db.Context));
        var other = TestData.AddDish(_db.Context, TestData.AddRestaurant(_db.Context));
        var order = TestData.AddOrder(_db.Context, TestData.AddCustomer(_db.Context, userId: 10));
        order.Items.Add(new OrderItem { Dish = first, Quantity = 1, UnitPrice = first.Price });
        await _db.Context.SaveChangesAsync();

        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateHandler().Handle(
            new AddOrderItemCommand(order.Id, new AddOrderItemDto(other.Id, 1)), CancellationToken.None));
    }

    // Недоступна страва або зачинений ресторан
    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public async Task Handle_DishUnavailableOrRestaurantClosed_ThrowsBusinessRule(bool isAvailable, bool isOpen)
    {
        var restaurant = TestData.AddRestaurant(_db.Context, isOpen: isOpen);
        var dish = TestData.AddDish(_db.Context, restaurant, isAvailable: isAvailable);
        var order = TestData.AddOrder(_db.Context, TestData.AddCustomer(_db.Context, userId: 10));
        await _db.Context.SaveChangesAsync();

        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateHandler().Handle(
            new AddOrderItemCommand(order.Id, new AddOrderItemDto(dish.Id, 1)), CancellationToken.None));
    }
}
