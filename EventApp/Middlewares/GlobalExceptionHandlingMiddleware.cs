using EventApp.Models;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace EventApp.Middlewares;

public class GlobalExceptionHandlingMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlingMiddleware> logger)
{
    private readonly RequestDelegate _next = next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger = logger;

    
    public async Task InvokeAsync(HttpContext httpContext, ProblemDetailsFactory problemDetailsFactory)
    {
        try
        {
            await _next(httpContext);
        }
        catch (Exception exception)
        {
            if (httpContext.Response.HasStarted)
                throw;
            
            await HandleException(httpContext, exception, problemDetailsFactory);
        }
    }

    private async Task HandleException(HttpContext httpContext, Exception exception, ProblemDetailsFactory problemDetailsFactory)
    {
        _logger.LogError(exception,
            "Unhandled exception. Method={Method}, Path={Path}, RequestId={RequestId}",
            httpContext.Request.Method,
            httpContext.Request.Path,
            httpContext.Request.Headers["x-request-id"]);
        
        var statusCode = StatusCodeMapping(exception);
        httpContext.Response.StatusCode = statusCode;

        var detail = statusCode == StatusCodes.Status500InternalServerError
            ? "Произошла внутренняя ошибка сервера."
            : exception.Message;

        var error = problemDetailsFactory.CreateProblemDetails(httpContext, statusCode, detail: detail);
        
        await httpContext.Response.WriteAsJsonAsync(
            error,
            options: null,
            contentType: "application/problem+json");
    }

    private static int StatusCodeMapping(Exception ex)
        => ex switch
        {
            EventValidationException => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        };
}