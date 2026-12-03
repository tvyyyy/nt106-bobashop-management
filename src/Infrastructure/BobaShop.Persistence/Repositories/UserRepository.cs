using BobaShop.Application.Interfaces;
using BobaShop.Domain.Entities;
using BobaShop.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace BobaShop.Persistence.Repositories;

public sealed class UserRepository(ApplicationDbContext db) : IUserRepository
{
    public Task<User?> FindByEmailAsync(string email, CancellationToken ct) =>
        db.Users.AsNoTracking().Include(u => u.Role).SingleOrDefaultAsync(u => u.Email == email, ct);
    public Task<User?> FindByIdAsync(int id, CancellationToken ct) =>
        db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.UserID == id, ct);
    public Task<bool> ExistsAsync(string email, string phone, CancellationToken ct) =>
        db.Users.AnyAsync(u => u.Email == email || u.Phone == phone, ct);
    public void Add(User user) => db.Users.Add(user);
}
