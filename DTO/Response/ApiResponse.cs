using System;

namespace Managament.DTO.Response;

public class ApiResponse<T>
{
    public string Code {get; set;}
    public string Message {get; set;}
    public T Data {get; set;}

    public static ApiResponse<T> Ok(T data, string message, string code)
        {
            return new ApiResponse<T>
            {
                Code = code,
                Message = message,
                Data = data
            };
        }

    public static ApiResponse<T> Fail(string code, string errorMessage)
    {
        return new ApiResponse<T>
        {
            Code = code,
            Message = errorMessage,
            Data = default
        };
    }
}
