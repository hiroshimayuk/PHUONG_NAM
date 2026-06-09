namespace PhuongNamCRM.Application.Interfaces;

/// <summary>
/// Service mã hóa/giải mã dữ liệu nhạy cảm (CCCD, số tài khoản ngân hàng...).
/// Sử dụng AES-256-GCM với key được wrap bằng RSA-OAEP (Hybrid Encryption).
/// </summary>
public interface IEncryptionService
{
    /// <summary>Mã hóa plaintext thành chuỗi Base64 an toàn lưu DB.</summary>
    string Encrypt(string plaintext);

    /// <summary>Giải mã chuỗi đã mã hóa. Trả null nếu không hợp lệ.</summary>
    string? Decrypt(string? ciphertext);

    /// <summary>Kiểm tra chuỗi có phải encrypted hay không (theo prefix marker).</summary>
    bool IsEncrypted(string? value);
}
