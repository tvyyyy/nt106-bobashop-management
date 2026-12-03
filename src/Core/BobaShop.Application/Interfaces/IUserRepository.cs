using BobaShop.Domain.Entities;

namespace BobaShop.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> FindByEmailAsync(string email, CancellationToken ct);
    Task<User?> FindByIdAsync(int id, CancellationToken ct);
    Task<bool> ExistsAsync(string email, string phone, CancellationToken ct);
    void Add(User user);
}
