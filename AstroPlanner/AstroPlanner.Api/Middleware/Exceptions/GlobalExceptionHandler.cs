using AstroPlanner.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace AstroPlanner.Api.Middleware.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var (statusCode, title, detail) = exception switch
            {
                KeyNotFoundException => (
                    StatusCodes.Status404NotFound,
                    "Resource Not Found",
                    "The requested resource was not found."),
                ConflictException => (
                    StatusCodes.Status409Conflict,
                    "Conflict",
                    "The request conflicts with an existing resource."),
                InvalidCredentialsException => (
                    StatusCodes.Status401Unauthorized,
                    "Unauthorized",
                    "Invalid email or password."),
                InvalidSessionException => (
                    StatusCodes.Status401Unauthorized,
                    "Unauthorized",
                    "The session is invalid or expired. Please sign in again."),
                _ => (
                    StatusCodes.Status500InternalServerError,
                    "Internal Server Error",
                    "An unexpected error occurred. Please try again later.")
            };

            if (statusCode >= StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(exception, "An unhandled exception occurred while processing {Path}.", httpContext.Request.Path);
            }
            else
            {
                _logger.LogInformation(
                    "Handled request error {ExceptionType} with status {StatusCode} for {Path}.",
                    exception.GetType().Name,
                    statusCode,
                    httpContext.Request.Path);
            }

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = httpContext.Request.Path
            };

            httpContext.Response.StatusCode = statusCode;
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}
