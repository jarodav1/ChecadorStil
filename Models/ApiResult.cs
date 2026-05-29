namespace ChecadorStil.WinForms.Models;

internal class ApiResult
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;

    public static ApiResult Ok(string message = "Operacion correcta") => new()
    {
        Success = true,
        Message = message
    };

    public static ApiResult Fail(string message) => new()
    {
        Success = false,
        Message = string.IsNullOrWhiteSpace(message) ? "Ocurrio un error." : message
    };
}

internal sealed class ApiResult<T> : ApiResult
{
    public T? Data { get; init; }

    public static ApiResult<T> Ok(T data, string message = "Operacion correcta") => new()
    {
        Success = true,
        Message = message,
        Data = data
    };

    public new static ApiResult<T> Fail(string message) => new()
    {
        Success = false,
        Message = string.IsNullOrWhiteSpace(message) ? "Ocurrio un error." : message
    };
}
