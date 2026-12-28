using FoodDelivery.BLL.Common;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;

namespace FoodDelivery.BLL.Features.Restaurants;

internal static class RestaurantAccess
{
    public static async Task<Restaurant> FindAsync(AppDbContext db, int id, CancellationToken ct)
    {
        return await db.Restaurants.FindAsync([id], ct)
            ?? throw new NotFoundException("Ресторан", id);
    }
}
