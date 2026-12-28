using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Restaurants;

public record GetRestaurantByIdQuery(int Id) : IRequest<RestaurantDto>;

public class GetRestaurantByIdHandler : IRequestHandler<GetRestaurantByIdQuery, RestaurantDto>
{
    private readonly AppDbContext _db;

    public GetRestaurantByIdHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<RestaurantDto> Handle(GetRestaurantByIdQuery request, CancellationToken ct)
    {
        return (await RestaurantAccess.FindAsync(_db, request.Id, ct)).ToDto();
    }
}
