using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Dishes;

public record GetDishesQuery(DishQuery Query) : IRequest<PagedResult<DishListItemDto>>;

public class GetDishesHandler : IRequestHandler<GetDishesQuery, PagedResult<DishListItemDto>>
{
    private readonly AppDbContext _db;

    public GetDishesHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<DishListItemDto>> Handle(GetDishesQuery request, CancellationToken ct)
    {
        var query = request.Query;
        IQueryable<Dish> dishes = _db.Dishes;

        if (query.RestaurantId is not null)
        {
            dishes = dishes.Where(d => d.RestaurantId == query.RestaurantId);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim().ToLower();
            dishes = dishes.Where(d => d.Name.ToLower().Contains(search));
        }

        if (query.OnlyAvailable)
        {
            dishes = dishes.Where(d => d.IsAvailable);
        }

        // SQLite не сортує decimal напряму, тому для ORDER BY ціна приводиться до double
        dishes = (query.SortBy, query.Desc) switch
        {
            ("price", false) => dishes.OrderBy(d => (double)d.Price).ThenBy(d => d.Id),
            ("price", true) => dishes.OrderByDescending(d => (double)d.Price).ThenBy(d => d.Id),
            (_, true) => dishes.OrderByDescending(d => d.Name).ThenBy(d => d.Id),
            _ => dishes.OrderBy(d => d.Name).ThenBy(d => d.Id),
        };

        return await dishes
            .Select(d => new DishListItemDto(
                d.Id, d.Name, d.Restaurant.Name, d.Price, d.WeightGrams, d.IsAvailable))
            .ToPagedResultAsync(query, ct);
    }
}
