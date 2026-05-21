using GYMAPI.Application.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GYMAPI.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unhandled API exception.");
            await WriteProblemAsync(context, exception);
        }
    }

    private static Task WriteProblemAsync(HttpContext context, Exception exception)
    {
        var problem = exception switch
        {
            NotFoundException => CreateProblem(StatusCodes.Status404NotFound, "Resource not found", exception.Message),
            RequestValidationException => CreateProblem(StatusCodes.Status400BadRequest, "Request is invalid", exception.Message),
            DbUpdateException => CreateProblem(
                StatusCodes.Status409Conflict,
                "Database update failed",
                "The requested change conflicts with existing gym data."),
            _ => CreateProblem(
                StatusCodes.Status500InternalServerError,
                "Unexpected server error",
                "The request could not be completed.")
        };

        context.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/problem+json";
        return context.Response.WriteAsJsonAsync(problem);
    }

    private static ProblemDetails CreateProblem(int statusCode, string title, string detail) =>
        new()
        {
            Status = statusCode,
            Title = title,
            Detail = detail
        };
}
