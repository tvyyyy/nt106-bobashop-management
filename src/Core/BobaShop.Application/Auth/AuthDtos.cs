using System.ComponentModel.DataAnnotations;
using BobaShop.Domain.Constants;
using BobaShop.Domain.Enums;

namespace BobaShop.Application.Auth;

public sealed class RegisterRequest(string fullName, string phone, string email, string password)
{
    [Required, StringLength(DbConstraints.NameMaxLength)]
    public string FullName { get; init; } = fullName;
    [Required, RegularExpression(@"^[0-9]{9,15}$")]
    public string Phone { get; init; } = phone;
    [Required, EmailAddress, StringLength(DbConstraints.EmailMaxLength)]
    public string Email { get; init; } = email;
    [Required, StringLength(128, MinimumLength = 8)]
    public string Password { get; init; } = password;
}

public sealed class LoginRequest(string email, string password)
{
    [Required, EmailAddress, StringLength(DbConstraints.EmailMaxLength)]
    public string Email { get; init; } = email;
    [Required, StringLength(128)]
    public string Password { get; init; } = password;
}

public record UserDto(int UserId, string FullName, string Phone, string Email, UserRole Role);
public record RegisterResponse(int UserId, string FullName, string Phone, string Email);
public record LoginUserResponse(int UserId, string FullName, string Email, string Role);
public record LoginResponse(string AccessToken, string TokenType, DateTime ExpiresAt, LoginUserResponse User)
{
    public DateTime ExpiresAtUtc => ExpiresAt;
}
public record ForgotPasswordRequest(string Email);
public record ResetPasswordRequest(string Email, string Otp, string NewPassword);
