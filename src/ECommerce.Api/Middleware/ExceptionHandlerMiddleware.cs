using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Models;
using ECommerce.Domain.Common;
using System.Net;
using System.Text.Json;

namespace ECommerce.Api.Middleware;

public class ExceptionHandlerMiddleware : IMiddleware
{
    private readonly ILogger<ExceptionHandlerMiddleware> _logger;

    public ExceptionHandlerMiddleware(ILogger<ExceptionHandlerMiddleware> logger)
    {
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi không xác định: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        HttpStatusCode statusCode = HttpStatusCode.InternalServerError;
        string message;
        string errorCode = ErrorCodes.InternalError;
        object? errors = null;

        switch (exception)
        {
            case ValidationException validationException:
                statusCode = HttpStatusCode.BadRequest;
                message = "Dữ liệu không hợp lệ.";
                errorCode = validationException.ErrorCode;
                errors = validationException.Errors;
                break;

            case ApiExceptionBase apiException:
                errorCode = apiException.ErrorCode;
                message = apiException.Message;

                switch (apiException)
                {
                    case BadRequestException _:
                        statusCode = HttpStatusCode.BadRequest;
                        errors = new Dictionary<string, string[]> { { "Error", new[] { apiException.Message } } };
                        break;
                    case UnauthorizedException _:
                        statusCode = HttpStatusCode.Unauthorized;
                        errors = new Dictionary<string, string[]> { { "Error", new[] { apiException.Message } } };
                        break;
                    case NotFoundException _:
                        statusCode = HttpStatusCode.NotFound;
                        errors = new Dictionary<string, string[]> { { "Error", new[] { apiException.Message } } };
                        break;
                }

                break;

            default:
                message = "Đã xảy ra lỗi không mong muốn.";
                break;
        }

        context.Response.StatusCode = (int)statusCode;
        var response = ApiResponse.Fail(message, errorCode, errors);
        return context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}