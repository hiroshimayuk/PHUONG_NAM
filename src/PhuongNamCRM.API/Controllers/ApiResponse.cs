namespace PhuongNamCRM.API.Controllers;

/// <summary>Standardized API response wrapper</summary>
public static class ApiResponse
{
    public static object Ok(object? data) => new
    {
        success = true,
        message = (string?)null,
        data,
        timestamp = DateTime.UtcNow
    };

    public static object OkMsg(string message) => new
    {
        success = true,
        message,
        data = (object?)null,
        timestamp = DateTime.UtcNow
    };

    public static object Ok(object data, string message) => new
    {
        success = true,
        message,
        data,
        timestamp = DateTime.UtcNow
    };

    public static object Fail(string message, IEnumerable<string>? errors = null) => new
    {
        success = false,
        message,
        errors,
        timestamp = DateTime.UtcNow
    };
}
