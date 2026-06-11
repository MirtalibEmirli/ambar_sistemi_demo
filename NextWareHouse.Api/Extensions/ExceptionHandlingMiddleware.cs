using System.Text.Json;
using Application.Common.Constants;
using Application.Common.Interfaces.Services;
using NextWareHouse.Api.Controllers.Base;
using ValidationException = Application.Common.Exceptions.ValidationException;

namespace NextWareHouse.Api.Extensions;

/// <summary>
/// Converts unhandled exceptions into the unified <see cref="ApiResponse{T}"/> envelope.
/// FluentValidation failures become 400; everything else becomes 500.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException validationException)
        {
            var localizer = context.RequestServices.GetRequiredService<ILocalizationService>();
            await WriteResponseAsync(context, StatusCodes.Status400BadRequest, new ApiResponse<IDictionary<string, string[]>>
            {
                Success = false,
                StatusCode = StatusCodes.Status400BadRequest,
                Message = localizer[nameof(ResponseMessages.ValidationError)],
                Data = validationException.Errors
            });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unhandled exception for {Path}", context.Request.Path);

            var localizer = context.RequestServices.GetRequiredService<ILocalizationService>();
            await WriteResponseAsync(context, StatusCodes.Status500InternalServerError, new ApiResponse<object>
            {
                Success = false,
                StatusCode = StatusCodes.Status500InternalServerError,
                Message = localizer[nameof(ResponseMessages.InternalServerError)],
                Data = null
            });
        }
    }

    private static async Task WriteResponseAsync<T>(HttpContext context, int statusCode, ApiResponse<T> body)
    {
        if (context.Response.HasStarted)
            return;

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var json = JsonSerializer.Serialize(body, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}

public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseCustomExceptionHandler(this IApplicationBuilder app)
        => app.UseMiddleware<ExceptionHandlingMiddleware>();
}
