namespace PedagoAI.Business.Common;

public class BusinessResult<T>
{
    public bool IsSuccess { get; private set; }
    public T? Data { get; private set; }
    public int StatusCode { get; private set; }
    public string? ErrorCode { get; private set; }
    public string? Message { get; private set; }
    public IDictionary<string, string[]>? ValidationErrors { get; private set; }

    public static BusinessResult<T> Success(T data, int statusCode = 200, string? message = null) => new()
    {
        IsSuccess = true,
        Data = data,
        StatusCode = statusCode,
        Message = message
    };

    public static BusinessResult<T> Failure(
        int statusCode,
        string errorCode,
        string message,
        IDictionary<string, string[]>? validationErrors = null) => new()
    {
        IsSuccess = false,
        StatusCode = statusCode,
        ErrorCode = errorCode,
        Message = message,
        ValidationErrors = validationErrors
    };
}
