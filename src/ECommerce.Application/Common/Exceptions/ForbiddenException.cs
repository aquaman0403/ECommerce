using ECommerce.Domain.Common;

namespace ECommerce.Application.Common.Exceptions;

/// <summary>
/// Exception được ném khi user không có quyền truy cập resource
/// </summary>
public class ForbiddenException : ApiExceptionBase
{
    public ForbiddenException(string message) : base(message, ErrorCodes.Forbidden)
    {
    }

    public ForbiddenException(string message, string errorCode) : base(message, errorCode)
    {
    }

    public ForbiddenException(string message, Exception innerException) : base(message, ErrorCodes.Forbidden, innerException)
    {
    }
}
