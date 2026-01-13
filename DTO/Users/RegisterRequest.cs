using System;
using System.ComponentModel.DataAnnotations;

namespace Managament.DTO.Users;

public class RegisterRequest
{
    [Required(ErrorMessage ="Không được để trống")]
    [EmailAddress(ErrorMessage ="Email không đúng định dạng")]
    public string email {get; set;} = null!;
    
    [Required(ErrorMessage ="Không được để mật khẩu")]
    [MinLength(8, ErrorMessage ="Mật khẩu phải hơn 8 ký tự")]
    public string password {get; set;} = null!;

    public string Role {get; set;} = "Staff";

    [Required(ErrorMessage ="Không được để trống")]
    public string FirstName {get; set;} = null!;

    [Required(ErrorMessage ="Không được để trống")]
    public string LastName {get; set;} = null!;
}
