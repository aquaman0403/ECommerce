using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Models;
using ECommerce.Domain.Common;
using System.Net;
using System.Text.Json;

namespace ECommerce.Api.Middleware;

public class ExceptionHandlerMiddleware(ILogger<ExceptionHandlerMiddleware> logger) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        var statusCode = HttpStatusCode.InternalServerError;
        string message;
        var errorCode = ErrorCodes.InternalError;
        object? errors = null;

        switch (exception)
        {
            case ValidationException validationException:
                logger.LogWarning("Validation failed: {Message}", validationException.Message);
                statusCode = HttpStatusCode.BadRequest;
                message = "Dữ liệu không hợp lệ.";
                errorCode = validationException.ErrorCode;
                errors = validationException.Errors;
                break;

            case ApiExceptionBase apiException:
                logger.LogWarning("{ExceptionType}: {Message}", apiException.GetType().Name, apiException.Message);
                errorCode = apiException.ErrorCode;
                message = apiException.Message;

                switch (apiException)
                {
                    case BadRequestException _:
                        statusCode = HttpStatusCode.BadRequest;
                        errors = new Dictionary<string, string[]> { { "Error", [apiException.Message] } };
                        break;
                    case UnauthorizedException _:
                        statusCode = HttpStatusCode.Unauthorized;
                        errors = new Dictionary<string, string[]> { { "Error", [apiException.Message] } };
                        break;
                    case ForbiddenException _:
                        statusCode = HttpStatusCode.Forbidden;
                        errors = new Dictionary<string, string[]> { { "Error", [apiException.Message] } };
                        break;
                    case NotFoundException _:
                        statusCode = HttpStatusCode.NotFound;
                        errors = new Dictionary<string, string[]> { { "Error", [apiException.Message] } };
                        break;
                }

                break;

            default:
                // Chỉ log Error với full stack trace cho unknown exceptions
                logger.LogError(exception, "Lỗi không xác định: {Message}", exception.Message);
                message = "Đã xảy ra lỗi không mong muốn.";
                break;
        }

        context.Response.StatusCode = (int)statusCode;
        var response = ApiResponse.Fail(message, errorCode, errors);
        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}