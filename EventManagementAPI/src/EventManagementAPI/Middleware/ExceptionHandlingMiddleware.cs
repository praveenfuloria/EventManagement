using System.Net;
using System.Text.Json;

namespace EventManagementAPI.Middleware;

/// <summary>
/// Global exception handling middleware
/// Catches unhandled exceptions and returns consistent error responses
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = new
        {
            message = exception.Message,
            status = context.Response.StatusCode
        };

        return exception switch
        {
            KeyNotFoundException => RespondWith(context, HttpStatusCode.NotFound, response),
            ArgumentException => RespondWith(context, HttpStatusCode.BadRequest, response),
            //ArgumentNullException => RespondWith(context, HttpStatusCode.BadRequest, response),
            InvalidOperationException => RespondWith(context, HttpStatusCode.BadRequest, response),
            UnauthorizedAccessException => RespondWith(context, HttpStatusCode.Unauthorized, response),
            _ => RespondWith(context, HttpStatusCode.InternalServerError, new
            {
                message = "An internal server error occurred",
                status = StatusCodes.Status500InternalServerError
            })
        };
    }

    private static Task RespondWith(HttpContext context, HttpStatusCode statusCode, object response)
    {
        context.Response.StatusCode = (int)statusCode;
        return context.Response.WriteAsJsonAsync(response);
    }
}
