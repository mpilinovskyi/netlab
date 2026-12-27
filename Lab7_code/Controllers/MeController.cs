using FoodDelivery.Api.Auth;
using FoodDelivery.Api.Dtos;
using FoodDelivery.Api.Errors;
using FoodDelivery.DAL.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Api.Controllers;

[ApiController]
[Route("api/me")]
[Authorize]
public class MeController : ControllerBase
{
    private readonly AppDbContext _db;

    public MeController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/me
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MeDto>> Get(CancellationToken ct)
    {
        var userId = User.GetUserId();

        // Користувача могли видалити, поки токен ще діє
        var user = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == userId, ct)
            ?? throw new NotFoundException("Користувач", userId);
        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.UserId == userId, ct);

        return new MeDto(user.Id, user.Email, user.Role.Name, customer?.Id, customer?.FullName);
    }
}
