using ECommerce.Domain.Common;

namespace ECommerce.Application.Common.Exceptions;

public class NotFoundException : ApiExceptionBase
{
    public NotFoundException(string message) : base(message, ErrorCodes.NotFound)
    {
    }

    public NotFoundException(string name, object key) : base($"Entity \"{name}\" ({key}) was not found.", ErrorCodes.NotFound)
    {
    }
}