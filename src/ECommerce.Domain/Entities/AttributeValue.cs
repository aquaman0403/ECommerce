using ECommerce.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Domain.Entities;

public class AttributeValue : BaseEntity<Guid>
{
    public Guid AttributeId { get; set; }

    [Required]
    [MaxLength(255)]
    public string Value { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }

    [MaxLength(32)]
    public string? ColorCode { get; set; }

    public virtual Attribute Attribute { get; set; } = null!;
    public virtual ICollection<SkuValue> SkuValues { get; set; } = new List<SkuValue>();
}