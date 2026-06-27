using System.Net;
using System.Text.Json;
using EmployeeManagement.API.Models;
using EmployeeManagement.API.Models.Exceptions;

namespace EmployeeManagement.API.Middleware;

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
            _logger.LogError(ex, "An unhandled exception occurred during request processing.");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        
        var responseHelper = exception switch
        {
            NotFoundException notFoundEx => new ApiResponseHelper(HttpStatusCode.NotFound, notFoundEx.Message),
            DuplicateKeyException duplicateEx => new ApiResponseHelper(HttpStatusCode.Conflict, duplicateEx.Message),
            ValidationException validationEx => new ApiResponseHelper(HttpStatusCode.BadRequest, validationEx.Message),
            _ => new ApiResponseHelper(HttpStatusCode.InternalServerError, "An unexpected error occurred. Please try again later.")
        };

        context.Response.StatusCode = (int)responseHelper.StatusCode;
        
        var jsonResponse = JsonSerializer.Serialize(responseHelper.Body, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        return context.Response.WriteAsync(jsonResponse);
    }

    private class ApiResponseHelper
    {
        public HttpStatusCode StatusCode { get; }
        public ApiResponse<object> Body { get; }

        public ApiResponseHelper(HttpStatusCode statusCode, string errorMessage)
        {
            StatusCode = statusCode;
            Body = ApiResponse<object>.FailureResponse(errorMessage, $"Request failed with status code {(int)statusCode}");
        }
    }
}
