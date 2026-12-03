using BobaShop.Application.Common.Exceptions;
using BobaShop.Application.Interfaces;
using BobaShop.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace BobaShop.Persistence.Repositories;

public sealed class UnitOfWork(ApplicationDbContext db) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken ct)
    {
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw new ConflictException("Dữ liệu đã tồn tại.");
        }
    }
}
