using ECommerce.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Domain.Entities;

public class Attribute : BaseEntity<int>
{
    [Required]
    [MaxLength(128)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(128)]
    public string Label { get; set; } = string.Empty;
    public int DisplayOrder { get; set; } = 0;

    public virtual ICollection<AttributeValue> AttributeValues { get; set; } = new List<AttributeValue>();
}