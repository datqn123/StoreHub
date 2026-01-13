using System;
using Managament.Data;
using Managament.DTO.Response;
using Managament.DTO.Users;
using Managament.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Managament.Services.Users;

public class UserService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserService(ApplicationDbContext applicationDbContext, IHttpContextAccessor httpContextAccessor)
    {
        _dbContext = applicationDbContext;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<ApiResponse<string>> create(RegisterRequest request)
    {
        var user = await _dbContext.accountUsers.FirstOrDefaultAsync(x => x.Email == request.email);
        if (user != null)
        {
            return ApiResponse<string>.Fail("1001", "Email is exist");
        }
        var newUser = new AccountUser
        {
            Email = request.email,
            Role = request.Role,
            Password = BCrypt.Net.BCrypt.HashPassword(request.password),
            UserProfile = new UserProfile
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                StoreId = 1
            }
        };
        await _dbContext.accountUsers.AddAsync(newUser);
        await _dbContext.SaveChangesAsync();

        return ApiResponse<string>.Ok("", "Register Success", "1000");
    }

    // get my profile
    public async Task<ApiResponse<UserResponse>> getMyProfile()
    {
        var userPrincipal = _httpContextAccessor.HttpContext?.User;
        var userIdString = userPrincipal?.FindFirst("id")?.Value;

        if (string.IsNullOrEmpty(userIdString))
        {
            return ApiResponse<UserResponse>.Fail("401", "User not exist");
        }
        if (!int.TryParse(userIdString, out int id))
        {
            return ApiResponse<UserResponse>.Fail("400", "Token not correcct");
        }

        var userInfor = await _dbContext.accountUsers.Include(x => x.UserProfile).FirstOrDefaultAsync(x => x.Id == id);
        if (userInfor == null)
        {
            return ApiResponse<UserResponse>.Fail("404", "Hồ sơ người dùng không tồn tại");
        }

        var userResponse = new UserResponse
        {
            Email = userInfor.Email ?? "",
            FullName = userInfor.UserProfile?.FullName ?? ""
        };

        return ApiResponse<UserResponse>.Ok(userResponse, "Lấy thông tin cá nhân thành công", "200");
    }

    

}
