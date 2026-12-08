using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.Api.Exceptions;

public sealed class GlobalExceptionHandler
    : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        ProblemDetails problem;

        if (exception is EventValidationException)
        {
            problem = new ValidationProblemDetails(
                new Dictionary<string, string[]>
                {
                    ["event"] = new[] { exception.Message }
                })
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Event validation failed."
            };
        }
        else
        {
            _logger.LogError(
                exception,
                "Unhandled exception occurred.");

            problem = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Internal server error.",
                Detail = "An unexpected error occurred."
            };
        }

        httpContext.Response.StatusCode =
            problem.Status!.Value;

        await httpContext.Response.WriteAsJsonAsync(
            problem,
            problem.GetType(),
            options: null,
            contentType: "application/problem+json",
            cancellationToken: cancellationToken);

        return true;
    }
}