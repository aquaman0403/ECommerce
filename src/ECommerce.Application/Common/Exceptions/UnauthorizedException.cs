using ECommerce.Domain.Common;

namespace ECommerce.Application.Common.Exceptions;

public class UnauthorizedException : ApiExceptionBase
{
    public UnauthorizedException(string message) : base(message, ErrorCodes.Unauthorized)
    {
    }
    
    public UnauthorizedException(string message, string errorCode) : base(message, errorCode)
    {
    }

    public UnauthorizedException(string message, Exception innerException) : base(message, ErrorCodes.Unauthorized, innerException)
    {
    }
}