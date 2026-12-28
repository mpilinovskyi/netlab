using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Restaurants;

public record UpdateRestaurantCommand(int Id, SaveRestaurantDto Dto) : IRequest;

public class UpdateRestaurantHandler : IRequestHandler<UpdateRestaurantCommand>
{
    private readonly AppDbContext _db;

    public UpdateRestaurantHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task Handle(UpdateRestaurantCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        var restaurant = await RestaurantAccess.FindAsync(_db, request.Id, ct);

        if (await _db.Restaurants.AnyAsync(r => r.Name == dto.Name && r.Id != request.Id, ct))
        {
            throw new ConflictException($"Ресторан з назвою «{dto.Name}» уже існує");
        }

        restaurant.Name = dto.Name;
        restaurant.Address = dto.Address;
        restaurant.MinOrderAmount = dto.MinOrderAmount;
        restaurant.IsOpen = dto.IsOpen;
        await _db.SaveChangesAsync(ct);
    }
}
