using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Orders;

public record RemoveOrderItemCommand(int OrderId, int LineId) : IRequest;

public class RemoveOrderItemHandler : IRequestHandler<RemoveOrderItemCommand>
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _user;

    public RemoveOrderItemHandler(AppDbContext db, ICurrentUser user)
    {
        _db = db;
        _user = user;
    }

    public async Task Handle(RemoveOrderItemCommand request, CancellationToken ct)
    {
        var order = await OrderAccess.FindOrderAsync(_db, _user, request.OrderId, ct);
        OrderAccess.EnsureItemsEditable(order);

        var item = await OrderAccess.FindItemAsync(_db, order.Id, request.LineId, ct);
        _db.OrderItems.Remove(item);
        await _db.SaveChangesAsync(ct);
    }
}
