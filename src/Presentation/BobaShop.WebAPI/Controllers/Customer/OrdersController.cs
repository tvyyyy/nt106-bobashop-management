using BobaShop.Application.Common.Constants;
using BobaShop.Application.Common.Exceptions;
using BobaShop.Application.DTOs.Orders;
using BobaShop.Application.Interfaces;
using BobaShop.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BobaShop.WebAPI.Controllers.Customer;

[ApiController, Authorize, Route(ApiRoutes.Orders.Base)]
public sealed class OrdersController(IOrderService orders) : ControllerBase
{
    private int UserId => int.TryParse(User.FindFirst("sub")?.Value, out var id) ? id : throw new UnauthorizedException("Token không hợp lệ.");

    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create(CreateOrderRequest request, CancellationToken ct)
    {
        var order = await orders.CreateAsync(UserId, request, ct);
        return CreatedAtAction(nameof(Get), new { id = order.OrderID }, order);
    }

    [HttpGet]
    public Task<IReadOnlyList<OrderSummaryDto>> List(
        [FromQuery] OrderStatus? status,
        [FromQuery] string? search,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken ct) => orders.ListAsync(UserId, status, search, from, to, ct);
    [HttpGet(ApiRoutes.Orders.ById)]
    public Task<OrderDto> Get(int id, CancellationToken ct) => orders.GetAsync(id, UserId, ct);
    [HttpPost(ApiRoutes.Orders.Cancel)]
    public async Task<IActionResult> Cancel(int id, CancelOrderRequest request, CancellationToken ct)
    {
        await orders.CancelAsync(id, UserId, request, ct);
        return NoContent();
    }
}
