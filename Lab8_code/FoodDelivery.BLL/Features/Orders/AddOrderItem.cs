using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Orders;

public record AddOrderItemCommand(int OrderId, AddOrderItemDto Dto) : IRequest<OrderItemDto>;

public class AddOrderItemHandler : IRequestHandler<AddOrderItemCommand, OrderItemDto>
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _user;

    public AddOrderItemHandler(AppDbContext db, ICurrentUser user)
    {
        _db = db;
        _user = user;
    }

    public async Task<OrderItemDto> Handle(AddOrderItemCommand request, CancellationToken ct)
    {
        var dto = request.Dto;

        // Замовлення існує (404), воно своє (403), статус New (409)
        var order = await OrderAccess.FindOrderAsync(_db, _user, request.OrderId, ct);
        OrderAccess.EnsureItemsEditable(order);

        var dish = await _db.Dishes.FindAsync([dto.DishId], ct)
            ?? throw new NotFoundException("Страва", dto.DishId);
        var restaurant = await _db.Restaurants.FindAsync([dish.RestaurantId], ct)
            ?? throw new NotFoundException("Ресторан", dish.RestaurantId);

        // Правило: страва доступна
        if (!dish.IsAvailable)
        {
            throw new BusinessRuleException($"Страва «{dish.Name}» зараз недоступна");
        }

        // Правило: ресторан відкритий
        if (!restaurant.IsOpen)
        {
            throw new BusinessRuleException($"Ресторан «{restaurant.Name}» зараз зачинений");
        }

        // Правило: усі страви з одного ресторану (ресторан замовлення — за першою позицією)
        var orderRestaurant = await _db.OrderItems
            .Where(i => i.OrderId == order.Id)
            .OrderBy(i => i.Id)
            .Select(i => new { i.Dish.RestaurantId, i.Dish.Restaurant.Name })
            .FirstOrDefaultAsync(ct);
        if (orderRestaurant is not null && orderRestaurant.RestaurantId != restaurant.Id)
        {
            throw new BusinessRuleException(
                $"У замовленні вже є страви ресторану «{orderRestaurant.Name}», " +
                $"а «{dish.Name}» — з ресторану «{restaurant.Name}»");
        }

        // Ціна копіюється: пізніша зміна в меню не змінює замовлення
        var item = new OrderItem
        {
            OrderId = order.Id,
            DishId = dish.Id,
            Quantity = dto.Quantity,
            UnitPrice = dish.Price,
        };
        _db.OrderItems.Add(item);
        await _db.SaveChangesAsync(ct);

        return new OrderItemDto(item.Id, dish.Id, dish.Name, item.Quantity, item.UnitPrice,
            item.Quantity * item.UnitPrice);
    }
}
