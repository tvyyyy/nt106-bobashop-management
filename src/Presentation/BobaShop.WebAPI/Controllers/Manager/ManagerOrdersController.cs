using BobaShop.Application.Common.Constants;
using BobaShop.Application.DTOs.Orders;
using BobaShop.Application.Interfaces;
using BobaShop.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BobaShop.WebAPI.Controllers.Manager;

[ApiController, Authorize(Policy = "AdminOnly"), Route(ApiRoutes.Manager.Orders.Base)]
public sealed class ManagerOrdersController(IOrderService orders) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<OrderSummaryDto>> List(OrderStatus? status, string? search, DateTime? from, DateTime? to, CancellationToken ct) =>
        orders.ListAsync(null, status, search, from, to, ct);
    [HttpGet(ApiRoutes.Manager.Orders.ById)]
    public Task<OrderDto> Get(int id, CancellationToken ct) => orders.GetAsync(id, null, ct);
    [HttpPut(ApiRoutes.Manager.Orders.Status)]
    public async Task<IActionResult> Update(int id, UpdateOrderStatusRequest request, CancellationToken ct)
    {
        await orders.UpdateStatusAsync(id, request, ct);
        return NoContent();
    }
}
