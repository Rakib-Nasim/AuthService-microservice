namespace AuthService.Application.Common.Models;

public class ApiResponse<T>
{
    public ApiResponse()
    {
    }

    public ApiResponse(bool success = true, string message = "", int statusCode = 200)
    {
        Success = success;
        Message = message;
        StatusCode = statusCode;
    }

    public ApiResponse(T data, bool success = true, string message = "", int statusCode = 200)
    {
        Data = data;
        Success = success;
        Message = message;
        StatusCode = statusCode;
    }

    public T? Data { get; set; }
    public bool Success { get; set; } = true;
    public string Message { get; set; } = string.Empty;
    public int StatusCode { get; set; } = 200;
}
