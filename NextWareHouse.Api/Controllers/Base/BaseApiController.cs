using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace NextWareHouse.Api.Controllers.Base;

/// <summary>
/// Base controller for every API controller. Centralizes MediatR access and maps
/// the <see cref="IResult{TSuccess, TError}"/> handler results into the unified
/// <see cref="ApiResponse{T}"/> envelope. Controllers never call Ok()/BadRequest() directly.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public abstract class BaseApiController : ControllerBase
{
    private IMediator? _mediator;

    protected IMediator Mediator =>
        _mediator ??= HttpContext.RequestServices.GetRequiredService<IMediator>();

    /// <summary>Maps a result that carries a payload of type <typeparamref name="T"/>.</summary>
    protected IActionResult Respond<T>(IResult<DomainSuccess<T>, DomainError> result)
    {
        if (result.IsSuccess)
        {
            var success = result.Value;
            return StatusCode(success.StatusCode, new ApiResponse<T>
            {
                Success = true,
                StatusCode = success.StatusCode,
                Message = success.Message,
                Data = success.ResponseValue
            });
        }

        var error = result.Error;
        return StatusCode(error.StatusCode, new ApiResponse<T>
        {
            Success = false,
            StatusCode = error.StatusCode,
            Message = error.Message,
            Data = default
        });
    }

    /// <summary>Maps a result without a payload (delete-style operations).</summary>
    protected IActionResult Respond(IResult<DomainSuccess, DomainError> result)
    {
        if (result.IsSuccess)
        {
            var success = result.Value;
            return StatusCode(success.StatusCode, new ApiResponse<object>
            {
                Success = true,
                StatusCode = success.StatusCode,
                Message = success.Message,
                Data = null
            });
        }

        var error = result.Error;
        return StatusCode(error.StatusCode, new ApiResponse<object>
        {
            Success = false,
            StatusCode = error.StatusCode,
            Message = error.Message,
            Data = null
        });
    }
}
