using Microsoft.AspNetCore.SignalR;

namespace PhuongNamCRM.API.Hubs;

public class NotificationHub : Hub
{
    // Cung cấp các method để client có thể gọi nếu cần
    // Hiện tại chỉ cần push từ server -> client, nên có thể để trống
}

public record NotificationMessage(
    string Title,
    string Message,
    string Type, // "success", "error", "info", "warning"
    DateTime Timestamp
);
