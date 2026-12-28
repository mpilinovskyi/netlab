using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Dishes;

public record GetDishByIdQuery(int Id) : IRequest<DishDetailsDto>;

public class GetDishByIdHandler : IRequestHandler<GetDishByIdQuery, DishDetailsDto>
{
    private readonly AppDbContext _db;

    public GetDishByIdHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<DishDetailsDto> Handle(GetDishByIdQuery request, CancellationToken ct)
    {
        var dish = await _db.Dishes
            .Where(d => d.Id == request.Id)
            .Select(d => new DishDetailsDto(
                d.Id, d.RestaurantId, d.Restaurant.Name, d.Name, d.Description,
                d.Price, d.WeightGrams, d.IsAvailable))
            .FirstOrDefaultAsync(ct);

        return dish ?? throw new NotFoundException("Страва", request.Id);
    }
}
