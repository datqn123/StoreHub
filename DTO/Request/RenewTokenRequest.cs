using System;

namespace Managament.DTO.Request;

public class RenewTokenRequest
{
    public string AccessToken {get; set;}
    public string RefreshToken {get; set;}
}
