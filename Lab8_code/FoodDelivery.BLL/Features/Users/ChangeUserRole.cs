using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Users;

public record ChangeUserRoleCommand(int Id, ChangeRoleDto Dto) : IRequest;

public class ChangeUserRoleHandler : IRequestHandler<ChangeUserRoleCommand>
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _user;

    public ChangeUserRoleHandler(AppDbContext db, ICurrentUser user)
    {
        _db = db;
        _user = user;
    }

    public async Task Handle(ChangeUserRoleCommand request, CancellationToken ct)
    {
        var user = await _db.Users.FindAsync([request.Id], ct)
            ?? throw new NotFoundException("Користувач", request.Id);

        // Інакше в системі може не лишитися жодного адміністратора
        if (request.Id == _user.UserId && request.Dto.Role != RoleNames.Admin)
        {
            throw new ConflictException("Не можна зняти роль Admin із себе");
        }

        var role = await _db.Roles.FirstAsync(r => r.Name == request.Dto.Role, ct);
        user.RoleId = role.Id;
        await _db.SaveChangesAsync(ct);
    }
}
