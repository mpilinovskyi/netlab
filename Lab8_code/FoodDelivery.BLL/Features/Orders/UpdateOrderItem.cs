using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Orders;

public record UpdateOrderItemCommand(int OrderId, int LineId, UpdateOrderItemDto Dto) : IRequest;

public class UpdateOrderItemHandler : IRequestHandler<UpdateOrderItemCommand>
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _user;

    public UpdateOrderItemHandler(AppDbContext db, ICurrentUser user)
    {
        _db = db;
        _user = user;
    }

    public async Task Handle(UpdateOrderItemCommand request, CancellationToken ct)
    {
        var order = await OrderAccess.FindOrderAsync(_db, _user, request.OrderId, ct);
        OrderAccess.EnsureItemsEditable(order);

        var item = await OrderAccess.FindItemAsync(_db, order.Id, request.LineId, ct);
        item.Quantity = request.Dto.Quantity;
        await _db.SaveChangesAsync(ct);
    }
}
