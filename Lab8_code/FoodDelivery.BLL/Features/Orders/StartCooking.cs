using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Orders;

public record StartCookingCommand(int Id) : IRequest;

public class StartCookingHandler : IRequestHandler<StartCookingCommand>
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _user;

    public StartCookingHandler(AppDbContext db, ICurrentUser user)
    {
        _db = db;
        _user = user;
    }

    public async Task Handle(StartCookingCommand request, CancellationToken ct)
    {
        var order = await OrderAccess.FindOrderAsync(_db, _user, request.Id, ct);
        OrderAccess.EnsureCanChangeStatus(order, OrderStatus.New, OrderStatus.Cooking);

        var lines = await _db.OrderItems
            .Where(i => i.OrderId == order.Id)
            .Select(i => new { i.Quantity, i.UnitPrice, i.Dish.Restaurant.Name, i.Dish.Restaurant.MinOrderAmount })
            .ToListAsync(ct);

        // Правило: на кухню передається лише непорожнє замовлення
        if (lines.Count == 0)
        {
            throw new BusinessRuleException("Не можна готувати порожнє замовлення");
        }

        // Правило: сума не менша за мінімальну суму ресторану
        var total = lines.Sum(l => l.Quantity * l.UnitPrice);
        var restaurant = lines[0];
        if (total < restaurant.MinOrderAmount)
        {
            throw new BusinessRuleException(
                $"Сума замовлення {total} менша за мінімальну суму ресторану «{restaurant.Name}»: {restaurant.MinOrderAmount}");
        }

        order.Status = OrderStatus.Cooking;
        await _db.SaveChangesAsync(ct);
    }
}
