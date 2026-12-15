using BobaShop.Application.Common.Constants;
using BobaShop.Application.Contracts;
using BobaShop.Application.DTOs.Menu;
using BobaShop.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BobaShop.WebAPI.Controllers.Customer;

[ApiController, Route(ApiRoutes.Categories.Base)]
public sealed class CategoriesController(IMenuService menu) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<IReadOnlyList<CategoryDto>>> List(CancellationToken ct) =>
        ApiResponse<IReadOnlyList<CategoryDto>>.Ok("Thành công.", await menu.GetCategoriesAsync(ct));
}
