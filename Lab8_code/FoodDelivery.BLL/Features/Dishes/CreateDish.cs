using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Dishes;

public record CreateDishCommand(SaveDishDto Dto) : IRequest<DishDto>;

public class CreateDishHandler : IRequestHandler<CreateDishCommand, DishDto>
{
    private readonly AppDbContext _db;

    public CreateDishHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<DishDto> Handle(CreateDishCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        await DishAccess.EnsureRestaurantExistsAsync(_db, dto.RestaurantId, ct);
        await DishAccess.EnsureNameIsFreeAsync(_db, dto, null, ct);

        var dish = new Dish
        {
            RestaurantId = dto.RestaurantId,
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            WeightGrams = dto.WeightGrams,
            IsAvailable = dto.IsAvailable,
        };
        _db.Dishes.Add(dish);
        await _db.SaveChangesAsync(ct);

        return dish.ToDto();
    }
}
