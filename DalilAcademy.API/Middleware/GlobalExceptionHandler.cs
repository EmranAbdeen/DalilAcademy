using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using static DalilAcademy.Core.Exceptions.AppExceptions;

namespace DalilAcademy.API.Middleware
{
    public class GlobalExceptionHandler(IProblemDetailsService problemDetails, ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
        {
            var (status, title) = exception switch
            {
                ValidationException => (400, "Validation failed"),
                NotFoundException => (404, "Resource not found"),
                ForbiddenException => (403, "Forbidden"),
                ConflictException => (409, "Conflict"),
                InvalidFileException => (400, "Invalid file"),
                PaymentFailedException => (400, "Payment failed"),
                HttpRequestException => (503, "Payment provider unavailable"),
                _ => (500, "An unexpected error occurred")
            };

            if (status == 500) 
                logger.LogError(exception, "Unhandled exception");
            
            context.Response.StatusCode = status;

            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = exception is NotFoundException
                    or ForbiddenException
                    or ConflictException
                    or InvalidFileException
                    or PaymentFailedException
                    or HttpRequestException
                    or UnauthorizedAccessException
                        ? exception.Message 
                        : null
            };

            if (exception is ValidationException ve)
                problem.Extensions["errors"] = ve.Errors.GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

            return await problemDetails.TryWriteAsync(new() { HttpContext = context, ProblemDetails = problem });
        }
    }
}
