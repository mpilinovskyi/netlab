using System.ComponentModel.DataAnnotations;
using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.DAL.Data;
using FoodDelivery.DAL.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.BLL.Features.Orders;

public record CreateOrderCommand(CreateOrderDto Dto) : IRequest<OrderDetailsDto>;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, OrderDetailsDto>
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _user;
    private readonly TimeProvider _time;

    public CreateOrderHandler(AppDbContext db, ICurrentUser user, TimeProvider time)
    {
        _db = db;
        _user = user;
        _time = time;
    }

    public async Task<OrderDetailsDto> Handle(CreateOrderCommand request, CancellationToken ct)
    {
        var dto = request.Dto;

        // Customer — профіль з токена, Staff і Admin — з тіла запиту
        var customerId = await OrderAccess.GetOwnCustomerIdAsync(_db, _user, ct)
            ?? dto.CustomerId
            ?? throw new ValidationException("Вкажіть клієнта (customerId)");

        var customer = await _db.Customers.FindAsync([customerId], ct)
            ?? throw new NotFoundException("Клієнт", customerId);

        var order = new Order
        {
            CustomerId = customer.Id,
            DeliveryAddress = dto.DeliveryAddress ?? customer.DefaultAddress,
            CreatedAt = _time.GetUtcNow().UtcDateTime,
            Status = OrderStatus.New,
        };
        _db.Orders.Add(order);
        await _db.SaveChangesAsync(ct);

        return (await OrderAccess.LoadDetailsAsync(_db, order.Id, ct))!;
    }
}
