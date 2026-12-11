using BobaShop.ClientNetworkLogic;
using AuthDtos = BobaShop.Application.Auth;

namespace BobaShop.CustomerApp.Services;

/// <summary>
/// Service xác thực gọi Web API thật theo hợp đồng API, lưu phiên vào SessionManager.
/// </summary>
public sealed class AuthService : IAuthService, IProfileService
{
    private const string DefaultTier = "Thành viên";

    private readonly ApiClient _apiClient;
    private AuthDtos.LoginUserResponse? _currentUser;

    public AuthService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public string? AccessToken => SessionManager.Current.AccessToken;

    public async Task<LoginResult> LoginAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        var result = await _apiClient.PostAsync<AuthDtos.LoginRequest, AuthDtos.LoginResponse>(
            "api/auth/login",
            new AuthDtos.LoginRequest(email, password),
            ct: cancellationToken);

        if (!result.Success || result.Data is null || string.IsNullOrEmpty(result.Data.AccessToken))
        {
            return LoginResult.Fail(result.Message);
        }

        _currentUser = result.Data.User;
        SessionManager.Current.SetSession(
            result.Data.AccessToken,
            result.Data.User?.UserId,
            result.Data.User?.FullName ?? string.Empty,
            result.Data.User?.Email ?? email,
            result.Data.User?.Role ?? string.Empty);

        return LoginResult.Ok(
            result.Data.AccessToken,
            result.Data.User?.FullName ?? string.Empty,
            result.Data.User?.Role ?? string.Empty);
    }

    public async Task<AuthActionResult> RegisterAsync(
        string fullName,
        string email,
        string phone,
        string password,
        CancellationToken cancellationToken = default)
    {
        var result = await _apiClient.PostAsync<AuthDtos.RegisterRequest, AuthDtos.RegisterResponse>(
            "api/auth/register",
            new AuthDtos.RegisterRequest(fullName, phone, email, password),
            ct: cancellationToken);
        return result.Success ? AuthActionResult.Ok() : AuthActionResult.Fail(result.Message);
    }

    public async Task<AuthActionResult> SendPasswordResetCodeAsync(string email, CancellationToken cancellationToken = default)
    {
        var result = await _apiClient.PostAsync<AuthDtos.ForgotPasswordRequest, object>(
            "api/auth/forgot-password",
            new AuthDtos.ForgotPasswordRequest(email),
            ct: cancellationToken);
        return result.Success ? AuthActionResult.Ok() : AuthActionResult.Fail(result.Message);
    }

    public async Task<AuthActionResult> ResetPasswordAsync(
        string email,
        string code,
        string newPassword,
        CancellationToken cancellationToken = default)
    {
        var result = await _apiClient.PostAsync<AuthDtos.ResetPasswordRequest, object>(
            "api/auth/reset-password",
            new AuthDtos.ResetPasswordRequest(email, code, newPassword),
            ct: cancellationToken);
        return result.Success ? AuthActionResult.Ok() : AuthActionResult.Fail(result.Message);
    }

    public Task<CustomerProfile> GetMyProfileAsync(CancellationToken cancellationToken = default)
    {
        if (_currentUser is null && !SessionManager.Current.IsAuthenticated)
        {
            throw new InvalidOperationException("Chưa có tài khoản nào đăng nhập.");
        }

        return Task.FromResult(new CustomerProfile(
            _currentUser?.FullName ?? SessionManager.Current.FullName,
            _currentUser?.Email ?? SessionManager.Current.Email,
            string.Empty,
            null,
            null,
            DefaultTier));
    }
}