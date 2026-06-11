using System.Net;

namespace Domain.Common.Entities;

/// <summary>
/// Common base for every domain response (success or error). Carries an HTTP-style
/// status code as a plain <c>int</c> so the Domain layer stays free of ASP.NET.
/// </summary>
public abstract record BaseDomainResponse(int StatusCode, string Message);

/// <summary>
/// Failure result returned by handlers via <c>Result.Failure&lt;TSuccess, DomainError&gt;(...)</c>.
/// </summary>
public record DomainError(int StatusCode, string Message) : BaseDomainResponse(StatusCode, Message)
{
    public static DomainError BadRequest(string message = "Bad request")
        => new((int)HttpStatusCode.BadRequest, message);

    public static DomainError Unauthorized(string message = "Unauthorized")
        => new((int)HttpStatusCode.Unauthorized, message);

    public static DomainError Forbidden(string message = "Forbidden")
        => new((int)HttpStatusCode.Forbidden, message);

    public static DomainError NotFound(string message = "Not found")
        => new((int)HttpStatusCode.NotFound, message);

    public static DomainError Conflict(string message = "Conflict")
        => new((int)HttpStatusCode.Conflict, message);

    public static DomainError ServerError(string message = "Internal server error")
        => new((int)HttpStatusCode.InternalServerError, message);
}

/// <summary>
/// Success result without payload (used by delete-style operations).
/// </summary>
public record DomainSuccess(int StatusCode, string Message) : BaseDomainResponse(StatusCode, Message)
{
    public static DomainSuccess OK(string message = "OK")
        => new((int)HttpStatusCode.OK, message);

    public static DomainSuccess Created(string message = "Created")
        => new((int)HttpStatusCode.Created, message);

    public static DomainSuccess NoContent(string message = "No content")
        => new((int)HttpStatusCode.NoContent, message);
}

/// <summary>
/// Success result carrying a payload of type <typeparamref name="T"/> (usually a DTO).
/// </summary>
public record DomainSuccess<T>(int StatusCode, T ResponseValue, string Message)
    : DomainSuccess(StatusCode, Message)
{
    public static DomainSuccess<T> OK(T responseValue, string message = "OK")
        => new((int)HttpStatusCode.OK, responseValue, message);

    public static DomainSuccess<T> Created(T responseValue, string message = "Created")
        => new((int)HttpStatusCode.Created, responseValue, message);
}
