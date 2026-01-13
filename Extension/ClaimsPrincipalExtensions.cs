using System.Security.Claims;

namespace Managament.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int? GetUserId(this ClaimsPrincipal user)
    {
        var value = user.FindFirst("id")?.Value; 
        
        if (int.TryParse(value, out int userId))
        {
            return userId;
        }

        // Nếu không tìm thấy hoặc parse lỗi -> Trả về 0 hoặc throw Exception tuỳ bạn
        return 0; 
    }

    public static int GetUserIdOrThrow(this ClaimsPrincipal user)
    {
        var userId = user.GetUserId(); // Tận dụng hàm cũ
        if (userId == null || userId == 0)
        {
            throw new UnauthorizedAccessException("Bạn chưa đăng nhập.");
        }
        return userId.Value;
    }
}