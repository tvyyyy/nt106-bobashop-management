using BobaShop.Application.Common.Constants;
using BobaShop.Application.Contracts;
using BobaShop.Application.DTOs.Menu;
using BobaShop.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BobaShop.WebAPI.Controllers.Customer;

[ApiController, Route(ApiRoutes.Tables.Base)]
public sealed class TablesController(IMenuService menu) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<IReadOnlyList<DiningTableDto>>> List(CancellationToken ct) =>
        ApiResponse<IReadOnlyList<DiningTableDto>>.Ok("Thành công.", await menu.GetTablesAsync(ct));
}
