namespace BobaShop.ClientNetworkLogic;

/// <summary>Lưu phiên đăng nhập hiện tại trên Client (JWT + thông tin người dùng).</summary>
public sealed class SessionManager
{
    public static SessionManager Current { get; } = new();

    private SessionManager() { }

    public int? UserId { get; private set; }
    public string? AccessToken { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Role { get; private set; } = string.Empty;

    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(AccessToken);

    public event EventHandler? SessionChanged;

    public void SetSession(string accessToken, int? userId, string fullName, string email, string role)
    {
        AccessToken = accessToken;
        UserId = userId;
        FullName = fullName ?? string.Empty;
        Email = email ?? string.Empty;
        Role = role ?? string.Empty;
        SessionChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Clear()
    {
        AccessToken = null;
        UserId = null;
        FullName = string.Empty;
        Email = string.Empty;
        Role = string.Empty;
        SessionChanged?.Invoke(this, EventArgs.Empty);
    }
}