using System.Net;
using System.Text.Json;
using FluentValidation;
using OfficeSpace.Application.Common.Exceptions;

namespace OfficeSpace.Api.Middleware;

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
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (status, body) = exception switch
        {
            ValidationException ve => (HttpStatusCode.BadRequest, new ErrorBody
            {
                Title = "Validation failed",
                Status = 400,
                Errors = ve.Errors.GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())
            }),
            AppException ae => (ToStatus(ae.StatusCode), new ErrorBody
            {
                Title = ae.Message,
                Status = ae.StatusCode,
                ErrorCode = ae.ErrorCode
            }),
            _ => (HttpStatusCode.InternalServerError, new ErrorBody
            {
                Title = "An unexpected error occurred.",
                Status = 500
            })
        };

        if ((int)status >= 500)
            _logger.LogError(exception, "Unhandled exception");

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)status;
        await context.Response.WriteAsync(JsonSerializer.Serialize(body));
    }

    private static HttpStatusCode ToStatus(int code) =>
        Enum.IsDefined(typeof(HttpStatusCode), code)
            ? (HttpStatusCode)code
            : HttpStatusCode.BadRequest;

    private sealed class ErrorBody
    {
        public string Title { get; set; } = "";
        public int Status { get; set; }
        public string? ErrorCode { get; set; }
        public Dictionary<string, string[]>? Errors { get; set; }
    }
}
