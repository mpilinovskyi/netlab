using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Orders;

public record GetOrdersQuery(OrderQuery Query, bool OnlyMine = false) : IRequest<PagedResult<OrderListItemDto>>;

public class GetOrdersHandler : IRequestHandler<GetOrdersQuery, PagedResult<OrderListItemDto>>
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _user;

    public GetOrdersHandler(AppDbContext db, ICurrentUser user)
    {
        _db = db;
        _user = user;
    }

    public async Task<PagedResult<OrderListItemDto>> Handle(GetOrdersQuery request, CancellationToken ct)
    {
        var query = request.Query;

        if (request.OnlyMine)
        {
            var myCustomerId = await OrderAccess.FindCurrentCustomerIdAsync(_db, _user, ct);
            return myCustomerId is null // в оператора й адміністратора профілю клієнта немає
                ? new PagedResult<OrderListItemDto>([], query.Page, query.PageSize, 0)
                : await OrderAccess.QueryOrdersAsync(_db, query, myCustomerId, ct);
        }

        var ownCustomerId = await OrderAccess.GetOwnCustomerIdAsync(_db, _user, ct);
        return await OrderAccess.QueryOrdersAsync(_db, query, ownCustomerId, ct);
    }
}
