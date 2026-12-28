using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Dishes;

public record DeleteDishCommand(int Id) : IRequest;

public class DeleteDishHandler : IRequestHandler<DeleteDishCommand>
{
    private readonly AppDbContext _db;

    public DeleteDishHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task Handle(DeleteDishCommand request, CancellationToken ct)
    {
        var dish = await DishAccess.FindAsync(_db, request.Id, ct);

        if (await _db.OrderItems.AnyAsync(i => i.DishId == request.Id, ct))
        {
            throw new ConflictException("Не можна видалити страву, яка є в замовленнях");
        }

        _db.Dishes.Remove(dish);
        await _db.SaveChangesAsync(ct);
    }
}
