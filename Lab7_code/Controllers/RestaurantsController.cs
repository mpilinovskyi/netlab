using FoodDelivery.Api.Auth;
using FoodDelivery.Api.Dtos;
using FoodDelivery.Api.Errors;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Api.Controllers;

[ApiController]
[Authorize(Policy = Policies.AdminOnly)]
[Route("api/restaurants")]
public class RestaurantsController : ControllerBase
{
    private readonly AppDbContext _db;

    public RestaurantsController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/restaurants
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<RestaurantDto>>> GetAll(CancellationToken ct)
    {
        return await _db.Restaurants
            .OrderBy(r => r.Name)
            .Select(r => r.ToDto())
            .ToListAsync(ct);
    }

    // GET /api/restaurants/5
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RestaurantDto>> GetById(int id, CancellationToken ct)
    {
        var restaurant = await FindRestaurantAsync(id, ct);
        return restaurant.ToDto();
    }

    // GET /api/restaurants/5/dishes — меню ресторану
    [HttpGet("{id:int}/dishes")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<DishDto>>> GetDishes(int id, CancellationToken ct)
    {
        await FindRestaurantAsync(id, ct);

        // Сортування за ціною виконується в пам'яті: SQLite обмежено підтримує decimal
        var dishes = await _db.Dishes.AsNoTracking()
            .Where(d => d.RestaurantId == id)
            .ToListAsync(ct);

        return dishes.OrderBy(d => d.Price).Select(d => d.ToDto()).ToList();
    }

    // POST /api/restaurants
    [HttpPost]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RestaurantDto>> Create(SaveRestaurantDto dto, CancellationToken ct)
    {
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

        return CreatedAtAction(nameof(GetById), new { id = restaurant.Id }, restaurant.ToDto());
    }

    // PUT /api/restaurants/5
    [HttpPut("{id:int}")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, SaveRestaurantDto dto, CancellationToken ct)
    {
        var restaurant = await FindRestaurantAsync(id, ct);

        if (await _db.Restaurants.AnyAsync(r => r.Name == dto.Name && r.Id != id, ct))
        {
            throw new ConflictException($"Ресторан з назвою «{dto.Name}» уже існує");
        }

        restaurant.Name = dto.Name;
        restaurant.Address = dto.Address;
        restaurant.MinOrderAmount = dto.MinOrderAmount;
        restaurant.IsOpen = dto.IsOpen;
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    // DELETE /api/restaurants/5
    [HttpDelete("{id:int}")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var restaurant = await FindRestaurantAsync(id, ct);

        if (await _db.Dishes.AnyAsync(d => d.RestaurantId == id, ct))
        {
            throw new ConflictException("Не можна видалити ресторан, у якому є страви");
        }

        _db.Restaurants.Remove(restaurant);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    private async Task<Restaurant> FindRestaurantAsync(int id, CancellationToken ct)
    {
        return await _db.Restaurants.FindAsync([id], ct)
            ?? throw new NotFoundException("Ресторан", id);
    }
}
