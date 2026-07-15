using System.Text.Json;
using WeatherApi.Models;
using WeatherApi.Services;

namespace WeatherApi.Middleware;

/// <summary>
/// Catches exceptions from anywhere in the pipeline and converts them into a
/// consistent JSON error shape: { code, message }. This means the React
/// frontend has exactly one error contract to handle, regardless of whether
/// the failure came from WeatherAPI.com, a bad request, or an unexpected bug.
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
        catch (WeatherApiException ex)
        {
            context.Response.StatusCode = ex.StatusCode;
            await WriteErrorAsync(context, ex.ErrorCode, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            context.Response.StatusCode = 500;
            await WriteErrorAsync(context, "INTERNAL_ERROR", "Something went wrong. Please try again.");
        }
    }

    private static Task WriteErrorAsync(HttpContext context, string code, string message)
    {
        context.Response.ContentType = "application/json";
        var error = new ApiErrorDto(code, message);
        return context.Response.WriteAsync(JsonSerializer.Serialize(error));
    }
}
