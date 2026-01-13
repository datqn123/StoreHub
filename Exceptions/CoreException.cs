using System;

namespace Managament.Exceptions;

public class CoreException
{

}

// 1. Lỗi xung đột dữ liệu (Trùng lặp) -> Trả về 409
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message) { }
}

// 2. Lỗi không đủ quyền (Chủ quán mới được làm) -> Trả về 403
public class ForbiddenException : Exception
{
    public ForbiddenException(string message) : base(message) { }
}
