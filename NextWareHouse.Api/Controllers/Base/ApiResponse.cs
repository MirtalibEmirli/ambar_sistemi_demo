namespace NextWareHouse.Api.Controllers.Base;

/// <summary>
/// The single response envelope returned by every endpoint.
/// Serialized as: { success, statusCode, message, updatedAt, data }.
/// </summary>
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime? UpdatedAt { get; set; }
    public T? Data { get; set; }
}
