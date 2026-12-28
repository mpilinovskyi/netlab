using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Orders;

public record GetCustomerOrdersQuery(int CustomerId, OrderQuery Query) : IRequest<PagedResult<OrderListItemDto>>;

public class GetCustomerOrdersHandler : IRequestHandler<GetCustomerOrdersQuery, PagedResult<OrderListItemDto>>
{
    private readonly AppDbContext _db;

    public GetCustomerOrdersHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<OrderListItemDto>> Handle(GetCustomerOrdersQuery request, CancellationToken ct)
    {
        if (!await _db.Customers.AnyAsync(c => c.Id == request.CustomerId, ct))
        {
            throw new NotFoundException("Клієнт", request.CustomerId);
        }

        return await OrderAccess.QueryOrdersAsync(_db, request.Query, request.CustomerId, ct);
    }
}
