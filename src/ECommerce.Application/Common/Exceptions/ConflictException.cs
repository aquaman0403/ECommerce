using ECommerce.Domain.Common;

namespace ECommerce.Application.Common.Exceptions;

public class ConflictException : ApiExceptionBase
{
    public ConflictException(string message) : base(message, ErrorCodes.Conflict) 
    {
    }
    
    public ConflictException(string message, string errorCode) : base(message, errorCode)
    {
    }

    public ConflictException(string message, string errorCode, Exception innerException) : base(message, errorCode, innerException)
    {
    }
}