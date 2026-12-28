using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Users;

public record GetUsersQuery(PageQuery Query) : IRequest<PagedResult<UserListItemDto>>;

public class GetUsersHandler : IRequestHandler<GetUsersQuery, PagedResult<UserListItemDto>>
{
    private readonly AppDbContext _db;

    public GetUsersHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<UserListItemDto>> Handle(GetUsersQuery request, CancellationToken ct)
    {
        return await _db.Users
            .OrderBy(u => u.Id)
            .Select(u => new UserListItemDto(u.Id, u.Email, u.Role.Name, u.IsActive, u.CreatedAt))
            .ToPagedResultAsync(request.Query, ct);
    }
}
