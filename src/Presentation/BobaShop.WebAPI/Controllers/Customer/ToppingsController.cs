using BobaShop.Application.Common.Constants;
using BobaShop.Application.Contracts;
using BobaShop.Application.DTOs.Menu;
using BobaShop.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BobaShop.WebAPI.Controllers.Customer;

[ApiController, Route(ApiRoutes.Toppings.Base)]
public sealed class ToppingsController(IMenuService menu) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<IReadOnlyList<ToppingDto>>> List(CancellationToken ct) =>
        ApiResponse<IReadOnlyList<ToppingDto>>.Ok("Thành công.", await menu.GetToppingsAsync(ct));
}
