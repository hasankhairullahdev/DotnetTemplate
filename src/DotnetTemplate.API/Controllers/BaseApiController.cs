using DotnetTemplate.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace DotnetTemplate.API.Controllers;

/// <summary>
/// Base controller dengan response wrapper helpers
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
public abstract class BaseApiController : ControllerBase
{
    /// <summary>
    /// Return success response dengan data
    /// </summary>
    protected IActionResult Ok<T>(T data, string? message = null)
    {
        var response = ApiResponse<T>.SuccessResponse(data, message);
        response.TraceId = HttpContext.TraceIdentifier;
        return base.Ok(response);
    }

    /// <summary>
    /// Return success response tanpa data
    /// </summary>
    protected IActionResult Ok(string? message = null)
    {
        var response = ApiResponse.SuccessResponse(message);
        response.TraceId = HttpContext.TraceIdentifier;
        return base.Ok(response);
    }

    /// <summary>
    /// Return paginated success response
    /// </summary>
    protected IActionResult OkPaginated<T>(
        List<T> data,
        int pageNumber,
        int pageSize,
        int totalCount,
        string? message = null)
    {
        var response = PaginatedApiResponse<T>.SuccessResponse(
            data, pageNumber, pageSize, totalCount, message);
        response.TraceId = HttpContext.TraceIdentifier;
        return base.Ok(response);
    }

    /// <summary>
    /// Return paginated response from PaginatedList
    /// </summary>
    protected IActionResult OkPaginated<T>(PaginatedList<T> paginatedList, string? message = null)
    {
        var response = PaginatedApiResponse<T>.SuccessResponse(
            paginatedList.Items,
            paginatedList.PageNumber,
            paginatedList.PageSize,
            paginatedList.TotalCount,
            message);
        response.TraceId = HttpContext.TraceIdentifier;
        return base.Ok(response);
    }

    /// <summary>
    /// Return created response (201)
    /// </summary>
    protected IActionResult Created<T>(T data, string? message = null)
    {
        var response = ApiResponse<T>.SuccessResponse(data, message ?? "Resource created successfully");
        response.TraceId = HttpContext.TraceIdentifier;
        return StatusCode(201, response);
    }

    /// <summary>
    /// Return bad request response (400)
    /// </summary>
    protected IActionResult BadRequest(string message, List<string>? errors = null)
    {
        var response = ApiResponse.FailureResponse(message, errors);
        response.TraceId = HttpContext.TraceIdentifier;
        return base.BadRequest(response);
    }

    /// <summary>
    /// Return bad request response dengan single error
    /// </summary>
    protected IActionResult BadRequest(string message, string error)
    {
        var response = ApiResponse.FailureResponse(message, error);
        response.TraceId = HttpContext.TraceIdentifier;
        return base.BadRequest(response);
    }

    /// <summary>
    /// Return not found response (404)
    /// </summary>
    protected IActionResult NotFound(string message)
    {
        var response = ApiResponse.FailureResponse(message);
        response.TraceId = HttpContext.TraceIdentifier;
        return base.NotFound(response);
    }

    /// <summary>
    /// Return unauthorized response (401)
    /// </summary>
    protected IActionResult Unauthorized(string message)
    {
        var response = ApiResponse.FailureResponse(message);
        response.TraceId = HttpContext.TraceIdentifier;
        return base.Unauthorized(response);
    }

    /// <summary>
    /// Return forbidden response (403)
    /// </summary>
    protected IActionResult Forbidden(string message)
    {
        var response = ApiResponse.FailureResponse(message);
        response.TraceId = HttpContext.TraceIdentifier;
        return StatusCode(403, response);
    }

    /// <summary>
    /// Return conflict response (409)
    /// </summary>
    protected IActionResult Conflict(string message, string? error = null)
    {
        var response = error != null
            ? ApiResponse.FailureResponse(message, error)
            : ApiResponse.FailureResponse(message);
        response.TraceId = HttpContext.TraceIdentifier;
        return StatusCode(409, response);
    }

    /// <summary>
    /// Return response based on Result object
    /// </summary>
    protected IActionResult FromResult(Result result)
    {
        if (result.IsSuccess)
        {
            return Ok(result.Message);
        }

        return BadRequest(result.Message ?? "Operation failed", result.Errors);
    }

    /// <summary>
    /// Return response based on Result<T> object
    /// </summary>
    protected IActionResult FromResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
        {
            return Ok(result.Data!, result.Message);
        }

        return BadRequest(result.Message ?? "Operation failed", result.Errors);
    }
}

// Made with Bob