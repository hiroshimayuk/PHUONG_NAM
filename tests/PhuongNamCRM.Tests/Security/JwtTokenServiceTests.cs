using Microsoft.Extensions.Configuration;
using PhuongNamCRM.Infrastructure.Security;
using FluentAssertions;

namespace PhuongNamCRM.Tests.Security;

/// <summary>
/// Unit tests cho JwtTokenService
/// </summary>
public class JwtTokenServiceTests
{
    private readonly JwtTokenService _sut;
    private const string TestSecret = "PhuongNam-Test-Secret-Key-2025-Min32Chars!!";
    private const string TestIssuer = "phuongnam.vn";

    public JwtTokenServiceTests()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Secret"] = TestSecret,
                ["Jwt:Issuer"] = TestIssuer,
                ["Jwt:ExpiryMinutes"] = "60"
            })
            .Build();

        _sut = new JwtTokenService(config);
    }

    // ── GenerateAccessToken ───────────────────────────────────────────────────

    [Fact]
    public void GenerateAccessToken_ShouldReturnNonEmptyString()
    {
        var token = _sut.GenerateAccessToken(1, "test@phuongnam.vn", "Sales");
        token.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void GenerateAccessToken_ShouldBe3Parts_JwtFormat()
    {
        // JWT = header.payload.signature (3 parts)
        var token = _sut.GenerateAccessToken(1, "test@phuongnam.vn", "Sales");
        token.Split('.').Should().HaveCount(3);
    }

    [Theory]
    [InlineData(1, "giamdoc@phuongnam.vn", "GiamDoc")]
    [InlineData(2, "quanly@phuongnam.vn", "QuanLy")]
    [InlineData(3, "sales@phuongnam.vn", "Sales")]
    public void GenerateAccessToken_VariousUsers_ShouldAllBeValid(int userId, string email, string role)
    {
        var token = _sut.GenerateAccessToken(userId, email, role);
        var claims = _sut.ValidateAccessToken(token);

        claims.Should().NotBeNull();
        claims!.Value.UserId.Should().Be(userId);
        claims.Value.Email.Should().Be(email);
        claims.Value.Role.Should().Be(role);
    }

    // ── ValidateAccessToken ───────────────────────────────────────────────────

    [Fact]
    public void ValidateAccessToken_ValidToken_ShouldReturnClaims()
    {
        var token = _sut.GenerateAccessToken(5, "user@phuongnam.vn", "Marketing");
        var result = _sut.ValidateAccessToken(token);

        result.Should().NotBeNull();
        result!.Value.UserId.Should().Be(5);
        result.Value.Email.Should().Be("user@phuongnam.vn");
        result.Value.Role.Should().Be("Marketing");
    }

    [Fact]
    public void ValidateAccessToken_InvalidToken_ShouldReturnNull()
    {
        var result = _sut.ValidateAccessToken("invalid.token.string");
        result.Should().BeNull();
    }

    [Fact]
    public void ValidateAccessToken_EmptyToken_ShouldReturnNull()
    {
        var result = _sut.ValidateAccessToken("");
        result.Should().BeNull();
    }

    [Fact]
    public void ValidateAccessToken_TamperedToken_ShouldReturnNull()
    {
        var token = _sut.GenerateAccessToken(1, "test@phuongnam.vn", "Sales");
        var parts = token.Split('.');
        // Tamper signature
        parts[2] = parts[2][..^3] + "XXX";
        var tampered = string.Join('.', parts);

        var result = _sut.ValidateAccessToken(tampered);
        result.Should().BeNull();
    }

    // ── GenerateRefreshToken ──────────────────────────────────────────────────

    [Fact]
    public void GenerateRefreshToken_ShouldReturnNonEmptyString()
    {
        var token = _sut.GenerateRefreshToken();
        token.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void GenerateRefreshToken_ShouldBeUnique()
    {
        // Refresh tokens phải unique mỗi lần tạo
        var t1 = _sut.GenerateRefreshToken();
        var t2 = _sut.GenerateRefreshToken();
        t1.Should().NotBe(t2);
    }
}
