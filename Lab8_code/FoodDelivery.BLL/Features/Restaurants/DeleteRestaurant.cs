using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Restaurants;

public record DeleteRestaurantCommand(int Id) : IRequest;

public class DeleteRestaurantHandler : IRequestHandler<DeleteRestaurantCommand>
{
    private readonly AppDbContext _db;

    public DeleteRestaurantHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task Handle(DeleteRestaurantCommand request, CancellationToken ct)
    {
        var restaurant = await RestaurantAccess.FindAsync(_db, request.Id, ct);

        if (await _db.Dishes.AnyAsync(d => d.RestaurantId == request.Id, ct))
        {
            throw new ConflictException("Не можна видалити ресторан, у якому є страви");
        }

        _db.Restaurants.Remove(restaurant);
        await _db.SaveChangesAsync(ct);
    }
}
