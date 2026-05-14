namespace PhuongNamCRM.Application.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(int userId, string email, string role);
    string GenerateRefreshToken();
    (int UserId, string Email, string Role)? ValidateAccessToken(string token);
}

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}

public interface IAuthService
{
    Task<AuthResult> LoginAsync(string email, string password, CancellationToken ct = default);
    Task<AuthResult> RefreshTokenAsync(string refreshToken, CancellationToken ct = default);
    Task LogoutAsync(int userId, CancellationToken ct = default);
}

public record AuthResult(
    bool Success,
    string? AccessToken = null,
    string? RefreshToken = null,
    int ExpiresIn = 0,
    UserInfo? User = null,
    string? ErrorMessage = null
);

public record UserInfo(
    int UserId,
    string FullName,
    string Email,
    string Role,
    string? AvatarUrl
);
