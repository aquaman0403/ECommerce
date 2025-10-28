namespace ECommerce.Application.Common.Exceptions;

public abstract class ApiExceptionBase : Exception
{
    public string ErrorCode { get; }

    protected ApiExceptionBase(string message, string errorCode) : base(message)
    {
        ErrorCode = errorCode;
    }

    protected ApiExceptionBase(string message, string errorCode, Exception innerException) : base(message, innerException)
    {
        ErrorCode = errorCode;
    }
}