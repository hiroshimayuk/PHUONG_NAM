using PhuongNamCRM.Application.Interfaces;

namespace PhuongNamCRM.Infrastructure.Security;

public class AuthService(IUserRepository userRepo, ITokenService tokenService, IPasswordHasher passwordHasher) : IAuthService
{
    public async Task<AuthResult> LoginAsync(string email, string password, CancellationToken ct = default)
    {
        var user = await userRepo.GetByEmailAsync(email, ct);
        if (user is null || !passwordHasher.Verify(password, user.PasswordHash))
            return new AuthResult(false, ErrorMessage: "Email hoặc mật khẩu không đúng.");

        var accessToken = tokenService.GenerateAccessToken(user.UserId, user.Email, user.Role.RoleName);
        var refreshToken = tokenService.GenerateRefreshToken();
        await userRepo.UpdateRefreshTokenAsync(user.UserId, refreshToken, DateTime.UtcNow.AddDays(30), ct);

        return new AuthResult(true,
            AccessToken: accessToken,
            RefreshToken: refreshToken,
            ExpiresIn: 3600,
            User: new UserInfo(user.UserId, user.FullName, user.Email, user.Role.RoleName, user.AvatarUrl));
    }

    public async Task<AuthResult> RefreshTokenAsync(string refreshToken, CancellationToken ct = default)
    {
        // In production: look up user by refresh token
        // Simplified: just validate and regenerate
        return new AuthResult(false, ErrorMessage: "Invalid refresh token.");
    }

    public async Task LogoutAsync(int userId, CancellationToken ct = default)
    {
        await userRepo.UpdateRefreshTokenAsync(userId, null, null, ct);
    }
}
