using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Restaurants;

public record CreateRestaurantCommand(SaveRestaurantDto Dto) : IRequest<RestaurantDto>;

public class CreateRestaurantHandler : IRequestHandler<CreateRestaurantCommand, RestaurantDto>
{
    private readonly AppDbContext _db;

    public CreateRestaurantHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<RestaurantDto> Handle(CreateRestaurantCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        if (await _db.Restaurants.AnyAsync(r => r.Name == dto.Name, ct))
        {
            throw new ConflictException($"Ресторан з назвою «{dto.Name}» уже існує");
        }

        var restaurant = new Restaurant
        {
            Name = dto.Name,
            Address = dto.Address,
            MinOrderAmount = dto.MinOrderAmount,
            IsOpen = dto.IsOpen,
        };
        _db.Restaurants.Add(restaurant);
        await _db.SaveChangesAsync(ct);

        return restaurant.ToDto();
    }
}
