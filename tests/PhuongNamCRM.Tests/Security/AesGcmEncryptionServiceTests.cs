using Microsoft.Extensions.Configuration;
using PhuongNamCRM.Infrastructure.Security;
using FluentAssertions;

namespace PhuongNamCRM.Tests.Security;

/// <summary>
/// Unit tests cho AesGcmEncryptionService
/// </summary>
public class AesGcmEncryptionServiceTests
{
    private readonly AesGcmEncryptionService _sut;

    public AesGcmEncryptionServiceTests()
    {
        // Tạo AES-256 key (32 bytes) hợp lệ cho test
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Encryption:Key"] = "VJkhTLF0WiOii7HQvJUxKM2uZ05f5evsQXU6gQII9N4=" // 32 bytes Base64
            })
            .Build();

        _sut = new AesGcmEncryptionService(config);
    }

    // ── Encrypt ──────────────────────────────────────────────────────────────

    [Fact]
    public void Encrypt_ShouldReturnEncryptedStringWithPrefix()
    {
        // Arrange
        const string plaintext = "079123456789";

        // Act
        var encrypted = _sut.Encrypt(plaintext);

        // Assert
        encrypted.Should().StartWith("ENC:v1:");
        encrypted.Should().NotBe(plaintext);
    }

    [Fact]
    public void Encrypt_ShouldProduceDifferentCiphertextEachCall()
    {
        // Arrange - AES-GCM dùng random nonce mỗi lần
        const string plaintext = "079123456789";

        // Act
        var enc1 = _sut.Encrypt(plaintext);
        var enc2 = _sut.Encrypt(plaintext);

        // Assert - Nonce khác nhau → ciphertext khác nhau (semantic security)
        enc1.Should().NotBe(enc2);
    }

    [Fact]
    public void Encrypt_AlreadyEncrypted_ShouldReturnSameValue()
    {
        // Arrange
        var encrypted = _sut.Encrypt("079123456789");

        // Act
        var doubleEncrypted = _sut.Encrypt(encrypted);

        // Assert - Không mã hóa lại nếu đã có prefix
        doubleEncrypted.Should().Be(encrypted);
    }

    [Theory]
    [InlineData("079123456789")]
    [InlineData("001099001234")]
    [InlineData("Nguyễn Văn A - CCCD đặc biệt 123!@#")]
    [InlineData("1")]
    public void Encrypt_VariousInputs_ShouldAlwaysHavePrefix(string plaintext)
    {
        var encrypted = _sut.Encrypt(plaintext);
        encrypted.Should().StartWith("ENC:v1:");
    }

    // ── Decrypt ──────────────────────────────────────────────────────────────

    [Fact]
    public void Decrypt_ValidCiphertext_ShouldReturnOriginalPlaintext()
    {
        // Arrange
        const string original = "079123456789";
        var encrypted = _sut.Encrypt(original);

        // Act
        var decrypted = _sut.Decrypt(encrypted);

        // Assert
        decrypted.Should().Be(original);
    }

    [Theory]
    [InlineData("079123456789")]
    [InlineData("001099001234")]
    [InlineData("Nguyễn Văn An - CCCD/CMND nhạy cảm!")]
    public void Decrypt_RoundTrip_ShouldBeIdempotent(string original)
    {
        var encrypted = _sut.Encrypt(original);
        var decrypted = _sut.Decrypt(encrypted);
        decrypted.Should().Be(original);
    }

    [Fact]
    public void Decrypt_Null_ShouldReturnNull()
    {
        var result = _sut.Decrypt(null);
        result.Should().BeNull();
    }

    [Fact]
    public void Decrypt_EmptyString_ShouldReturnNull()
    {
        var result = _sut.Decrypt("");
        result.Should().BeNull();
    }

    [Fact]
    public void Decrypt_NotEncryptedString_ShouldReturnOriginal()
    {
        // Nếu chuỗi chưa encrypt (không có prefix), trả về nguyên
        const string plain = "plaintext_no_prefix";
        var result = _sut.Decrypt(plain);
        result.Should().Be(plain);
    }

    [Fact]
    public void Decrypt_TamperedCiphertext_ShouldReturnNull()
    {
        // Arrange - Tamper với ciphertext (authentication tag sẽ fail)
        var encrypted = _sut.Encrypt("079123456789");
        var tampered = encrypted[..^5] + "XXXXX"; // Thay 5 ký tự cuối

        // Act
        var result = _sut.Decrypt(tampered);

        // Assert - AES-GCM phát hiện tampered data
        result.Should().BeNull();
    }

    [Fact]
    public void Decrypt_InvalidBase64_ShouldReturnNull()
    {
        var result = _sut.Decrypt("ENC:v1:!not-valid-base64!!!");
        result.Should().BeNull();
    }

    // ── IsEncrypted ───────────────────────────────────────────────────────────

    [Fact]
    public void IsEncrypted_WithPrefix_ShouldReturnTrue()
    {
        var encrypted = _sut.Encrypt("079123456789");
        _sut.IsEncrypted(encrypted).Should().BeTrue();
    }

    [Fact]
    public void IsEncrypted_PlainText_ShouldReturnFalse()
    {
        _sut.IsEncrypted("079123456789").Should().BeFalse();
    }

    [Fact]
    public void IsEncrypted_Null_ShouldReturnFalse()
    {
        _sut.IsEncrypted(null).Should().BeFalse();
    }

    [Fact]
    public void IsEncrypted_EmptyString_ShouldReturnFalse()
    {
        _sut.IsEncrypted("").Should().BeFalse();
    }

    // ── Config Validation ─────────────────────────────────────────────────────

    [Fact]
    public void Constructor_MissingKey_ShouldThrowInvalidOperationException()
    {
        var emptyConfig = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>())
            .Build();

        var act = () => new AesGcmEncryptionService(emptyConfig);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Encryption:Key*");
    }

    [Fact]
    public void Constructor_WrongKeyLength_ShouldThrowInvalidOperationException()
    {
        var badConfig = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Encryption:Key"] = Convert.ToBase64String(new byte[16]) // 16 bytes thay vì 32
            })
            .Build();

        var act = () => new AesGcmEncryptionService(badConfig);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*32 bytes*");
    }
}
