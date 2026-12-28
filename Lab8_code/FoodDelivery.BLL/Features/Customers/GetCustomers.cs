using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Customers;

public record GetCustomersQuery(PageQuery Query) : IRequest<PagedResult<CustomerListItemDto>>;

public class GetCustomersHandler : IRequestHandler<GetCustomersQuery, PagedResult<CustomerListItemDto>>
{
    private readonly AppDbContext _db;

    public GetCustomersHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<CustomerListItemDto>> Handle(GetCustomersQuery request, CancellationToken ct)
    {
        return await _db.Customers
            .OrderBy(c => c.FullName).ThenBy(c => c.Id)
            .Select(c => new CustomerListItemDto(
                c.Id,
                c.FullName,
                c.User != null ? c.User.Email : null,
                _db.Orders.Count(o => o.CustomerId == c.Id)))
            .ToPagedResultAsync(request.Query, ct);
    }
}
