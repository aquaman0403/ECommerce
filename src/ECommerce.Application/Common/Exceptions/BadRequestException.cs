using ECommerce.Domain.Common;

namespace ECommerce.Application.Common.Exceptions;

public class BadRequestException : ApiExceptionBase
{
    public BadRequestException(string message) : base(message, ErrorCodes.BadRequest) 
    {
    }

    public BadRequestException(string message, string errorCode) : base(message, errorCode)
    {
    }

    public BadRequestException(string message, Exception innerException) : base(message, ErrorCodes.BadRequest, innerException)
    {
    }
}