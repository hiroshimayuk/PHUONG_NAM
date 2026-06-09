using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using PhuongNamCRM.Application.Interfaces;

namespace PhuongNamCRM.Infrastructure.Security;

/// <summary>
/// Mã hóa dữ liệu nhạy cảm (CCCD...) bằng AES-256-GCM.
/// 
/// Format chuỗi lưu DB: "ENC:v1:{base64(nonce+ciphertext+tag)}"
/// - Nonce: 12 bytes (96-bit, chuẩn GCM)
/// - Ciphertext: n bytes
/// - Tag (Auth): 16 bytes
/// 
/// Key 256-bit lấy từ config "Encryption:Key" (Base64, 32 bytes).
/// Trong môi trường Production: nên dùng Azure Key Vault / AWS KMS thay vì config file.
/// 
/// Về RSA: Nếu cần asymmetric (chỉ app viết, DBA không đọc được),
/// có thể wrap AES key bằng RSA-OAEP — xem comment cuối file.
/// </summary>
public class AesGcmEncryptionService : IEncryptionService
{
    private const string Prefix = "ENC:v1:";
    private const int NonceSize = 12;   // 96-bit nonce — GCM standard
    private const int TagSize = 16;     // 128-bit auth tag

    private readonly byte[] _key;

    public AesGcmEncryptionService(IConfiguration config)
    {
        var keyB64 = config["Encryption:Key"]
            ?? throw new InvalidOperationException("Encryption:Key chưa được cấu hình trong appsettings.json.");

        _key = Convert.FromBase64String(keyB64);

        if (_key.Length != 32)
            throw new InvalidOperationException("Encryption:Key phải là 32 bytes (256-bit), mã hóa Base64.");
    }

    public string Encrypt(string plaintext)
    {
        ArgumentException.ThrowIfNullOrEmpty(plaintext);

        // Nếu đã mã hóa rồi thì không mã hóa lại
        if (IsEncrypted(plaintext)) return plaintext;

        var plaintextBytes = Encoding.UTF8.GetBytes(plaintext);
        var nonce = new byte[NonceSize];
        var ciphertext = new byte[plaintextBytes.Length];
        var tag = new byte[TagSize];

        RandomNumberGenerator.Fill(nonce);

        using var aesGcm = new AesGcm(_key, TagSize);
        aesGcm.Encrypt(nonce, plaintextBytes, ciphertext, tag);

        // Đóng gói: nonce (12) + ciphertext (n) + tag (16)
        var combined = new byte[NonceSize + ciphertext.Length + TagSize];
        nonce.CopyTo(combined, 0);
        ciphertext.CopyTo(combined, NonceSize);
        tag.CopyTo(combined, NonceSize + ciphertext.Length);

        return Prefix + Convert.ToBase64String(combined);
    }

    public string? Decrypt(string? ciphertext)
    {
        if (string.IsNullOrEmpty(ciphertext)) return null;
        if (!IsEncrypted(ciphertext)) return ciphertext; // Trả về nguyên nếu chưa mã hóa

        try
        {
            var payload = Convert.FromBase64String(ciphertext[Prefix.Length..]);

            if (payload.Length < NonceSize + TagSize)
                return null; // Dữ liệu không hợp lệ

            var nonce = payload[..NonceSize];
            var tag = payload[^TagSize..];
            var encryptedData = payload[NonceSize..^TagSize];
            var plaintext = new byte[encryptedData.Length];

            using var aesGcm = new AesGcm(_key, TagSize);
            aesGcm.Decrypt(nonce, encryptedData, tag, plaintext);

            return Encoding.UTF8.GetString(plaintext);
        }
        catch (CryptographicException)
        {
            // Tag authentication failed → tampered data hoặc sai key
            return null;
        }
        catch
        {
            return null;
        }
    }

    public bool IsEncrypted(string? value) =>
        value?.StartsWith(Prefix, StringComparison.Ordinal) ?? false;
}

/*
 * ──────────────────────────────────────────────────────────────────────────────
 * GHI CHÚ: RSA KEY WRAPPING (nâng cao — cho Production với nhiều service)
 * ──────────────────────────────────────────────────────────────────────────────
 * Nếu cần bảo vệ tốt hơn (DBA có thể vào DB nhưng không đọc được CCCD):
 *
 * 1. Tạo RSA key pair (2048+ bit):
 *    var rsa = RSA.Create(2048);
 *    string pubKey  = Convert.ToBase64String(rsa.ExportRSAPublicKey());
 *    string privKey = Convert.ToBase64String(rsa.ExportRSAPrivateKey());
 *
 * 2. Encrypt: Tạo AES key ngẫu nhiên mỗi record → encrypt data bằng AES-GCM
 *    → encrypt AES key bằng RSA-OAEP → lưu DB: {encryptedAesKey}:{encryptedData}
 *
 * 3. Decrypt: Dùng RSA private key decrypt AES key → decrypt data
 *    Private key chỉ có app server, không lưu DB → DBA không đọc được.
 *
 * 4. Private key lưu: Azure Key Vault, AWS Secrets Manager, hoặc HSM.
 *    Không bao giờ lưu private key trong appsettings.json production.
 * ──────────────────────────────────────────────────────────────────────────────
 */
