using FoodDelivery.Api.Auth;
using FoodDelivery.BLL.Common;
using FoodDelivery.BLL.Dtos;
using FoodDelivery.BLL.Features.Orders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // GET /api/orders — Customer отримує лише свої замовлення
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedResult<OrderListItemDto>>> GetAll([FromQuery] OrderQuery query, CancellationToken ct)
    {
        return await _mediator.Send(new GetOrdersQuery(query), ct);
    }

    // GET /api/me/orders — маршрут з "/" не додається до префікса api/orders
    [HttpGet("/api/me/orders")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PagedResult<OrderListItemDto>>> GetMine([FromQuery] OrderQuery query, CancellationToken ct)
    {
        return await _mediator.Send(new GetOrdersQuery(query, OnlyMine: true), ct);
    }

    // GET /api/customers/2/orders
    [HttpGet("/api/customers/{customerId:int}/orders")]
    [Authorize(Policy = Policies.StaffOnly)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResult<OrderListItemDto>>> GetByCustomer(
        int customerId, [FromQuery] OrderQuery query, CancellationToken ct)
    {
        return await _mediator.Send(new GetCustomerOrdersQuery(customerId, query), ct);
    }

    // GET /api/orders/5
    [HttpGet("{id:int}")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDetailsDto>> GetById(int id, CancellationToken ct)
    {
        return await _mediator.Send(new GetOrderByIdQuery(id), ct);
    }

    // POST /api/orders
    [HttpPost]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDetailsDto>> Create(CreateOrderDto dto, CancellationToken ct)
    {
        var order = await _mediator.Send(new CreateOrderCommand(dto), ct);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    // POST /api/orders/5/items
    [HttpPost("{id:int}/items")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrderItemDto>> AddItem(int id, AddOrderItemDto dto, CancellationToken ct)
    {
        var item = await _mediator.Send(new AddOrderItemCommand(id, dto), ct);
        return CreatedAtAction(nameof(GetById), new { id }, item);
    }

    // PUT /api/orders/5/items/12
    [HttpPut("{id:int}/items/{lineId:int}")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateItem(int id, int lineId, UpdateOrderItemDto dto, CancellationToken ct)
    {
        await _mediator.Send(new UpdateOrderItemCommand(id, lineId, dto), ct);
        return NoContent();
    }

    // DELETE /api/orders/5/items/12
    [HttpDelete("{id:int}/items/{lineId:int}")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RemoveItem(int id, int lineId, CancellationToken ct)
    {
        await _mediator.Send(new RemoveOrderItemCommand(id, lineId), ct);
        return NoContent();
    }

    // POST /api/orders/5/start-cooking — New → Cooking
    [HttpPost("{id:int}/start-cooking")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [Authorize(Policy = Policies.StaffOnly)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> StartCooking(int id, CancellationToken ct)
    {
        await _mediator.Send(new StartCookingCommand(id), ct);
        return NoContent();
    }

    // POST /api/orders/5/dispatch — Cooking → OnTheWay
    [HttpPost("{id:int}/dispatch")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [Authorize(Policy = Policies.StaffOnly)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Dispatch(int id, CancellationToken ct)
    {
        await _mediator.Send(new DispatchOrderCommand(id), ct);
        return NoContent();
    }

    // POST /api/orders/5/deliver — OnTheWay → Delivered
    [HttpPost("{id:int}/deliver")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [Authorize(Policy = Policies.StaffOnly)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Deliver(int id, CancellationToken ct)
    {
        await _mediator.Send(new DeliverOrderCommand(id), ct);
        return NoContent();
    }

    // POST /api/orders/5/cancel — New → Cancelled
    [HttpPost("{id:int}/cancel")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancel(int id, CancellationToken ct)
    {
        await _mediator.Send(new CancelOrderCommand(id), ct);
        return NoContent();
    }
}
