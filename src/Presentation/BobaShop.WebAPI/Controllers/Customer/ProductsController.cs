using BobaShop.Application.Common.Constants;
using BobaShop.Application.Contracts;
using BobaShop.Application.DTOs.Menu;
using BobaShop.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BobaShop.WebAPI.Controllers.Customer;

[ApiController, Route(ApiRoutes.Products.Base)]
public sealed class ProductsController(IMenuService menu) : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<IReadOnlyList<ProductDto>>> List([FromQuery] ProductQuery query, CancellationToken ct) =>
        ApiResponse<IReadOnlyList<ProductDto>>.Ok("Thành công.", await menu.GetProductsAsync(query, ct));

    [HttpGet(ApiRoutes.Products.ById)]
    public async Task<ApiResponse<ProductDto>> Get(int id, CancellationToken ct) =>
        ApiResponse<ProductDto>.Ok("Thành công.", await menu.GetProductAsync(id, ct));
}
