using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Restaurants;

public record GetRestaurantsQuery() : IRequest<List<RestaurantDto>>;

public class GetRestaurantsHandler : IRequestHandler<GetRestaurantsQuery, List<RestaurantDto>>
{
    private readonly AppDbContext _db;

    public GetRestaurantsHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<RestaurantDto>> Handle(GetRestaurantsQuery request, CancellationToken ct)
    {
        return await _db.Restaurants
            .OrderBy(r => r.Name)
            .Select(r => new RestaurantDto(r.Id, r.Name, r.Address, r.MinOrderAmount, r.IsOpen))
            .ToListAsync(ct);
    }
}
