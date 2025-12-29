namespace ECommerce.Domain.Common;

/// <summary>
/// Interface for entities with audit timestamps.
/// Used by EF Core SaveChanges interceptor to set CreatedAt/UpdatedAt.
/// </summary>
public interface IAuditableEntity
{
    DateTime CreatedAt { get; set; }
    DateTime? UpdatedAt { get; set; }
}
