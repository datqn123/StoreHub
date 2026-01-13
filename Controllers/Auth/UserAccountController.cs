using Managament.Data;
using Managament.DTO.Response;
using Managament.DTO.Users;
using Managament.Models.Entities;
using Managament.Services.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Managament.Controllers
{
    [Route("api/user")]
    [ApiController]
    public class UserAccountController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly UserService _userService;

        public UserAccountController(ApplicationDbContext dbContext, UserService userService)
        {
            _dbContext = dbContext;
            _userService = userService;
        }

        // lấy user theo id
        [HttpGet("{id}")]
        public async Task<AccountUser?> getById(int id)
        {
            return await _dbContext.accountUsers.FirstOrDefaultAsync(x => x.Id == id);
        }

        // get my profile
        [HttpGet("my-infor")]
        public async Task<ApiResponse<UserResponse>> getMyProfile()
        {
            return await _userService.getMyProfile();
        }

        // tạo user
        [HttpPost("create")]
        public async Task<ApiResponse<string>> Create([FromBody] RegisterRequest request) 
        {
            return await _userService.create(request);
        }

    }
}
