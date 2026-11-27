namespace PedagoAI.Application.Common;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? Message { get; set; }
    public string? ErrorCode { get; set; }
    public IDictionary<string, string[]>? Errors { get; set; }

    public static ApiResponse<T> Ok(T data, string? message = null) => new()
    {
        Success = true,
        Data = data,
        Message = message
    };

    public static ApiResponse<T> Fail(string errorCode, string message, IDictionary<string, string[]>? errors = null) => new()
    {
        Success = false,
        ErrorCode = errorCode,
        Message = message,
        Errors = errors
    };
}

public record ApplicationResult<T>(int StatusCode, ApiResponse<T> Response);
