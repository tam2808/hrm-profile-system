using System.Text.Json;
using HRM.Profile.API.Common;

namespace HRM.Profile.API.Middleware;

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
        catch (AppException ex)
        {
            _logger.LogWarning(ex, "Handled application exception: {MsgCode} - {Message}", ex.MsgCode, ex.Message);
            await WriteErrorResponseAsync(context, ex.StatusCode, ex.MsgCode, ex.Message, ex.Errors);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled system exception");
            await WriteErrorResponseAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "ERR_INTERNAL_SERVER",
                "Đã xảy ra lỗi hệ thống. Vui lòng thử lại sau.",
                null);
        }
    }

    private static async Task WriteErrorResponseAsync(
        HttpContext context,
        int statusCode,
        string msgCode,
        string message,
        object? errors)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json; charset=utf-8";

        var payload = new ErrorResponse
        {
            StatusCode = statusCode,
            MsgCode = msgCode,
            Message = message,
            Errors = errors,
            Timestamp = DateTime.UtcNow
        };

        var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}
