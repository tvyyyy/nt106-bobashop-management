using System.Security.Cryptography;
using System.Text;
using BobaShop.Application.Auth;
using BobaShop.Domain.Entities;
using BobaShop.Domain.Enums;
using BobaShop.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace BobaShop.Infrastructure.Auth;

public sealed class PasswordResetService(ApplicationDbContext db, IPasswordHasher hasher,
    IEmailSender emailSender, IOtpGenerator otpGenerator) : IPasswordResetService
{
    public async Task ForgotPasswordAsync(string email, CancellationToken ct)
    {
        var normalized = email.Trim().ToLowerInvariant();
        var user = await db.Users.SingleOrDefaultAsync(u => u.Email == normalized, ct);
        if (user is null) return;
        var now = DateTime.UtcNow;
        var latest = await db.PasswordResetTokens.Where(t => t.UserID == user.UserID).OrderByDescending(t => t.CreatedAt).FirstOrDefaultAsync(ct);
        if (latest is not null && latest.CreatedAt > now.AddSeconds(-60)) return;
        var otp = otpGenerator.Generate();
        db.PasswordResetTokens.Add(new PasswordResetToken { UserID = user.UserID, TokenHash = HashOtp(otp), CreatedAt = now, ExpiresAt = now.AddMinutes(10) });
        await db.SaveChangesAsync(ct);
        await emailSender.SendPasswordResetCodeAsync(user.Email, otp, ct);
    }

    public async Task<bool> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken ct)
    {
        var user = await db.Users.SingleOrDefaultAsync(u => u.Email == request.Email.Trim().ToLowerInvariant(), ct);
        if (user is null) return false;
        var now = DateTime.UtcNow;
        var token = await db.PasswordResetTokens.Where(t => t.UserID == user.UserID && t.UsedAt == null && t.ExpiresAt > now)
            .OrderByDescending(t => t.CreatedAt).FirstOrDefaultAsync(ct);
        if (token is null || !CryptographicOperations.FixedTimeEquals(Convert.FromHexString(token.TokenHash), Convert.FromHexString(HashOtp(request.Otp)))) return false;
        token.UsedAt = now;
        user.PasswordHash = hasher.Hash(request.NewPassword);
        await db.SaveChangesAsync(ct);
        return true;
    }

    private static string HashOtp(string otp) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(otp)));
}
