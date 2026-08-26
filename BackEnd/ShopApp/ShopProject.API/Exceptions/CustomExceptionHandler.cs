using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ShopProject.Domain.Exceptions;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ShopProject.API.Exceptions
{
    public class CustomExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<CustomExceptionHandler> _logger;
        private readonly IHostEnvironment _env;

        public CustomExceptionHandler(ILogger<CustomExceptionHandler> logger, IHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            _logger.LogError(exception, "Unhandled exception occurred: {Message}", exception.Message);

            var (statusCode, title, detail, errors) = exception switch
            {
                FluentValidation.ValidationException valEx => (
                    StatusCodes.Status400BadRequest,
                    "Validation Error",
                    "One or more validation failures occurred.",
                    valEx.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}").ToArray()
                ),

                InsufficientStockException stockEx => (
                    StatusCodes.Status400BadRequest,
                    "Insufficient Stock",
                    stockEx.Message,
                    new[] { stockEx.Message }
                ),

                NotFoundException notFoundEx => (
                    StatusCodes.Status404NotFound,
                    "Resource Not Found",
                    notFoundEx.Message,
                    new[] { notFoundEx.Message }
                ),

                ConcurrencyConflictException concurrencyEx => (
                    StatusCodes.Status409Conflict,
                    "Concurrency Conflict",
                    concurrencyEx.Message,
                    new[] { concurrencyEx.Message }
                ),

                DbUpdateConcurrencyException => (
                    StatusCodes.Status409Conflict,
                    "Concurrency Conflict",
                    "The record was modified by another operation. Please retry.",
                    new[] { "Concurrency token mismatch detected." }
                ),

                BadRequestException badReqEx => (
                    StatusCodes.Status400BadRequest,
                    "Bad Request",
                    badReqEx.Message,
                    new[] { badReqEx.Message }
                ),

                ForbiddenAccessException forbiddenEx => (
                    StatusCodes.Status403Forbidden,
                    "Forbidden",
                    forbiddenEx.Message,
                    new[] { forbiddenEx.Message }
                ),

                UnauthorizedAccessException unauthEx => (
                    StatusCodes.Status401Unauthorized,
                    "Unauthorized",
                    unauthEx.Message,
                    new[] { unauthEx.Message }
                ),

                _ => (
                    StatusCodes.Status500InternalServerError,
                    "Internal Server Error",
                    _env.IsDevelopment() ? exception.ToString() : "An unexpected internal server error occurred.",
                    Array.Empty<string>()
                )
            };

            httpContext.Response.StatusCode = statusCode;

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = httpContext.Request.Path
            };

            if (errors.Length > 0)
            {
                problemDetails.Extensions["errors"] = errors;
            }

            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
            return true;
        }
    }
}
