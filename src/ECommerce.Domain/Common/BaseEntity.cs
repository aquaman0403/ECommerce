using System.ComponentModel.DataAnnotations;

namespace ECommerce.Domain.Common;

public abstract class BaseEntity<TId>
{
    [Key]
    public TId Id { get; protected set; } = default!;
}