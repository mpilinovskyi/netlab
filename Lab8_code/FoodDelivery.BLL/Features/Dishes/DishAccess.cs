using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Dishes;

internal static class DishAccess
{
    public static async Task<Dish> FindAsync(AppDbContext db, int id, CancellationToken ct)
    {
        return await db.Dishes.FindAsync([id], ct)
            ?? throw new NotFoundException("Страва", id);
    }

    public static async Task EnsureRestaurantExistsAsync(AppDbContext db, int restaurantId, CancellationToken ct)
    {
        if (!await db.Restaurants.AnyAsync(r => r.Id == restaurantId, ct))
        {
            throw new NotFoundException("Ресторан", restaurantId);
        }
    }

    // Назва має бути унікальною лише в межах ресторану
    public static async Task EnsureNameIsFreeAsync(AppDbContext db, SaveDishDto dto, int? ownId, CancellationToken ct)
    {
        if (await db.Dishes.AnyAsync(
                d => d.RestaurantId == dto.RestaurantId && d.Name == dto.Name && d.Id != ownId, ct))
        {
            throw new ConflictException($"Страва «{dto.Name}» уже є в меню цього ресторану");
        }
    }
}
