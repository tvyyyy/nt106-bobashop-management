using BobaShop.Application.Common.Exceptions;
using BobaShop.Application.DTOs.Menu;
using BobaShop.Application.Interfaces;

namespace BobaShop.Application.Services;

public sealed class MenuService(IMenuRepository repository) : IMenuService
{
    public Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken ct) => repository.GetCategoriesAsync(ct);
    public Task<IReadOnlyList<ProductDto>> GetProductsAsync(ProductQuery query, CancellationToken ct) => repository.GetProductsAsync(query, ct);
    public async Task<ProductDto> GetProductAsync(int id, CancellationToken ct) =>
        await repository.FindProductAsync(id, ct) ?? throw new NotFoundException("Không tìm thấy món.");
    public Task<IReadOnlyList<ToppingDto>> GetToppingsAsync(CancellationToken ct) => repository.GetToppingsAsync(ct);
    public Task<IReadOnlyList<DiningTableDto>> GetTablesAsync(CancellationToken ct) => repository.GetTablesAsync(ct);
}
