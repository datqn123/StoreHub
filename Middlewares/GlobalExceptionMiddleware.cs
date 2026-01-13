using System.Net;
using System.Text.Json;
using Managament.Exceptions;
using Managament.DTO.Response; // Namespace chứa ApiResponse của bạn

namespace Managament.Middlewares;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // Cho request đi tiếp
            await _next(context);
        }
        catch (Exception ex)
        {
            // Bắt mọi lỗi văng ra từ Controller/Service
            _logger.LogError(ex, "Lỗi hệ thống: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        // Mặc định là lỗi 500 (Internal Server Error)
        var statusCode = (int)HttpStatusCode.InternalServerError;
        var errorCode = "ERROR_SYSTEM"; // Mã lỗi mặc định
        var message = "Đã có lỗi xảy ra phía máy chủ.";

        // --- PHÂN LOẠI LỖI (MAPPING) ---
        switch (exception)
        {
            // --- NHÓM 400: BAD REQUEST ---
            case ArgumentException:
            case FormatException:
            case InvalidOperationException:
                statusCode = (int)HttpStatusCode.BadRequest;
                errorCode = "VAL_ERR";
                break;

            // --- NHÓM 404: NOT FOUND ---
            case KeyNotFoundException:
            case FileNotFoundException:
                statusCode = (int)HttpStatusCode.NotFound;
                errorCode = "NOT_FOUND";
                break;

            // --- NHÓM 401: UNAUTHORIZED ---
            case UnauthorizedAccessException:
                statusCode = (int)HttpStatusCode.Unauthorized;
                errorCode = "AUTH_FAIL";
                break;

            // --- NHÓM 501: CHƯA LÀM ---
            case NotImplementedException:
                statusCode = (int)HttpStatusCode.NotImplemented;
                errorCode = "NOT_IMPL";
                message = "Tính năng này đang được phát triển.";
                break;
            case ConflictException:
                statusCode = (int)HttpStatusCode.Conflict; // 409
                errorCode = "DATA_CONFLICT";
                break;

            case ForbiddenException:
                statusCode = (int)HttpStatusCode.Forbidden; // 403
                errorCode = "AUTH_FORBIDDEN";
                break;

            // --- DEFAULT ---
            default:
                statusCode = (int)HttpStatusCode.InternalServerError;
                errorCode = "SYS_ERR";
                break;
        }

        context.Response.StatusCode = statusCode;

        // --- TẠO RESPONSE THEO FORMAT CỦA BẠN ---
        // Dùng ApiResponse<string> vì data lỗi thường là null
        var response = ApiResponse<string>.Fail(errorCode, message);

        // Cấu hình để JSON trả về chữ thường (camelCase) cho Frontend dễ đọc
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var json = JsonSerializer.Serialize(response, options);
        await context.Response.WriteAsync(json);
    }
}