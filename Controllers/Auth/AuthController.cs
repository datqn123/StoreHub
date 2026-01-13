using Managament.Data;
using Managament.DTO.Request;
using Managament.DTO.Response;
using Managament.Models.Entities;
using Managament.Services.Auth;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Managament.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController (AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
           var token = await _authService.login(request);
           if(token == null)
            {
                return BadRequest(ApiResponse<LoginResponse>.Fail("1001", "Tài khoản hoặc mật khẩu không đúng"));
            }
            return Ok(ApiResponse<LoginResponse>.Ok(token, "Đăng nhập thành công", "1000"));
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] LogoutRequest request)
        {
            var isLogout = await _authService.Logout(request.RefreshToken);
            if(!isLogout) return BadRequest(ApiResponse<string>.Fail("1001", "Đăng xuất thất bại"));
            return Ok("Đăng xuất thành công");
        }

        [HttpPost("renew-token")]
        public async Task<IActionResult> RenewToken ([FromBody] RenewTokenRequest request)
        {
            var data = await _authService.RenewToken(request.AccessToken, request.RefreshToken);
            if(data == null ) return BadRequest(ApiResponse<string>.Fail("1001", "renew token thất bại"));
            return Ok(data);
        }
    }
}
