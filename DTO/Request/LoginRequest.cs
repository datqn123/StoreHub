using System.ComponentModel.DataAnnotations;

namespace Managament.DTO.Request
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
        [EmailAddress(ErrorMessage ="Email không đúng")]
        public string Email { get; set; }

        [Required(ErrorMessage ="Mật khẩu không được để trống")]
        [MinLength(8, ErrorMessage ="Mật khẩu ít nhất 8 ký tự")]
        public string Password { get; set; }
    }
}
