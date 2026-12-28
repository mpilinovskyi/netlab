using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Dishes;

public record UpdateDishCommand(int Id, SaveDishDto Dto) : IRequest;

public class UpdateDishHandler : IRequestHandler<UpdateDishCommand>
{
    private readonly AppDbContext _db;

    public UpdateDishHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task Handle(UpdateDishCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        var dish = await DishAccess.FindAsync(_db, request.Id, ct);
        await DishAccess.EnsureRestaurantExistsAsync(_db, dto.RestaurantId, ct);
        await DishAccess.EnsureNameIsFreeAsync(_db, dto, request.Id, ct);

        dish.RestaurantId = dto.RestaurantId;
        dish.Name = dto.Name;
        dish.Description = dto.Description;
        dish.Price = dto.Price;
        dish.WeightGrams = dto.WeightGrams;
        dish.IsAvailable = dto.IsAvailable;
        await _db.SaveChangesAsync(ct);
    }
}
