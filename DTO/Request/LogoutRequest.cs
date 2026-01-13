using System;
using System.ComponentModel.DataAnnotations;

namespace Managament.DTO.Request;

public class LogoutRequest
{
    [Required(ErrorMessage = "Token không được để trống")]
    public string RefreshToken { get; set; } = null!;
}
