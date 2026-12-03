using BobaShop.Application.DTOs.Menu;

namespace BobaShop.Application.Interfaces;

public interface IMenuRepository
{
    Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken ct);
    Task<IReadOnlyList<ProductDto>> GetProductsAsync(ProductQuery query, CancellationToken ct);
    Task<ProductDto?> FindProductAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<ToppingDto>> GetToppingsAsync(CancellationToken ct);
    Task<IReadOnlyList<DiningTableDto>> GetTablesAsync(CancellationToken ct);
}

public interface IMenuService
{
    Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken ct);
    Task<IReadOnlyList<ProductDto>> GetProductsAsync(ProductQuery query, CancellationToken ct);
    Task<ProductDto> GetProductAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<ToppingDto>> GetToppingsAsync(CancellationToken ct);
    Task<IReadOnlyList<DiningTableDto>> GetTablesAsync(CancellationToken ct);
}
