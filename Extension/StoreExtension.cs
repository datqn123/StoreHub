using Managament.Models.Entities.Store;

namespace Managament.Extensions;

public static class StoreExtensions
{
    public static void EnsureValid(this StoreUser? user)
    {
        if (user == null) 
            throw new UnauthorizedAccessException("Bạn không thuộc về cửa hàng này.");
            
        if (user.IsDeleted) 
            throw new UnauthorizedAccessException("Tài khoản đã bị xoá.");
            
        if (!user.IsActive) 
            throw new UnauthorizedAccessException("Tài khoản đang bị khoá.");
    }
}