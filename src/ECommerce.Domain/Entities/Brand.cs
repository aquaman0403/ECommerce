using ECommerce.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Domain.Entities;

public class Brand : AuditableEntity<int>
{
    [Required]
    [MaxLength(128)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(512)]
    public string? LogoUrl { get; set; }
    public string? Description { get; set; }
    public bool IsPublished { get; set; } = false;
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}