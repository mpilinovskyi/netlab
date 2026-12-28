using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Restaurants;

public record GetRestaurantDishesQuery(int Id) : IRequest<List<DishDto>>;

public class GetRestaurantDishesHandler : IRequestHandler<GetRestaurantDishesQuery, List<DishDto>>
{
    private readonly AppDbContext _db;

    public GetRestaurantDishesHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<DishDto>> Handle(GetRestaurantDishesQuery request, CancellationToken ct)
    {
        await RestaurantAccess.FindAsync(_db, request.Id, ct);

        // Сортування за ціною виконується в пам'яті: SQLite обмежено підтримує decimal
        var dishes = await _db.Dishes.AsNoTracking()
            .Where(d => d.RestaurantId == request.Id)
            .ToListAsync(ct);

        return dishes.OrderBy(d => d.Price).Select(d => d.ToDto()).ToList();
    }
}
