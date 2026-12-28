using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Orders;

public record DispatchOrderCommand(int Id) : IRequest;

public class DispatchOrderHandler : IRequestHandler<DispatchOrderCommand>
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _user;

    public DispatchOrderHandler(AppDbContext db, ICurrentUser user)
    {
        _db = db;
        _user = user;
    }

    public async Task Handle(DispatchOrderCommand request, CancellationToken ct)
    {
        var order = await OrderAccess.FindOrderAsync(_db, _user, request.Id, ct);
        OrderAccess.EnsureCanChangeStatus(order, OrderStatus.Cooking, OrderStatus.OnTheWay);

        order.Status = OrderStatus.OnTheWay;
        await _db.SaveChangesAsync(ct);
    }
}
