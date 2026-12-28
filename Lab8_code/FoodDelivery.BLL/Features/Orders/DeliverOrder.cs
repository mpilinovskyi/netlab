using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Orders;

public record DeliverOrderCommand(int Id) : IRequest;

public class DeliverOrderHandler : IRequestHandler<DeliverOrderCommand>
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _user;

    public DeliverOrderHandler(AppDbContext db, ICurrentUser user)
    {
        _db = db;
        _user = user;
    }

    public async Task Handle(DeliverOrderCommand request, CancellationToken ct)
    {
        var order = await OrderAccess.FindOrderAsync(_db, _user, request.Id, ct);
        OrderAccess.EnsureCanChangeStatus(order, OrderStatus.OnTheWay, OrderStatus.Delivered);

        order.Status = OrderStatus.Delivered;
        await _db.SaveChangesAsync(ct);
    }
}
