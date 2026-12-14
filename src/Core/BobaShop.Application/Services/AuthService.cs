using BobaShop.Application.Auth;
using BobaShop.Application.Common.Exceptions;
using BobaShop.Application.Interfaces;
using BobaShop.Domain.Entities;
using BobaShop.Domain.Enums;

namespace BobaShop.Application.Services;

public sealed class AuthService(IUserRepository users, IUnitOfWork unitOfWork, IPasswordHasher passwords,
    IJwtTokenService jwt, IPasswordResetService resets) : IAuthService
{
    public async Task<RegisterResponse?> RegisterAsync(RegisterRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var phone = request.Phone.Trim();
        if (await users.ExistsAsync(email, phone, ct))
            throw new ConflictException("Email hoặc số điện thoại đã được sử dụng.");
        var user = new User { RoleID = (int)UserRole.Customer, FullName = request.FullName.Trim(),
            Email = email, Phone = phone, PasswordHash = passwords.Hash(request.Password) };
        users.Add(user);
        await unitOfWork.SaveChangesAsync(ct);
        return new(user.UserID, user.FullName, user.Phone, user.Email);
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        var user = await users.FindByEmailAsync(request.Email.Trim().ToLowerInvariant(), ct);
        if (user is null || !passwords.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedException("Email hoặc mật khẩu không đúng.");
        if (user.Status == UserStatus.Locked)
            throw new ForbiddenException("Tài khoản đã bị khóa.");
        var token = jwt.CreateToken(user, user.Role.RoleName);
        return new(token.Token, "Bearer", token.ExpiresAt, new(user.UserID, user.FullName, user.Email, user.Role.RoleName));
    }

    public async Task<UserDto> GetCurrentUserAsync(int id, CancellationToken ct)
    {
        var user = await users.FindByIdAsync(id, ct) ?? throw new UnauthorizedException("Tài khoản không tồn tại.");
        return new(user.UserID, user.FullName, user.Phone, user.Email, (UserRole)user.RoleID);
    }

    public Task ForgotPasswordAsync(string email, CancellationToken ct) => resets.ForgotPasswordAsync(email, ct);
    public Task<bool> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken ct) => resets.ResetPasswordAsync(request, ct);
}
