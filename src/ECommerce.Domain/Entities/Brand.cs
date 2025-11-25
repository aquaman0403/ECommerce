using ECommerce.Domain.Common;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Domain.Entities;

[Index(nameof(Slug), IsUnique = true)]
public class Brand : AuditableEntity<Guid>
{
    [Required]
    [MaxLength(128)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    [Unicode(false)]
    public string Slug { get; set; } = string.Empty;
    
    [MaxLength(512)]
    public string? LogoUrl { get; set; }
    public string? Description { get; set; }
    public bool IsPublished { get; set; } = false;
    public bool IsDeleted { get; set; } = false;
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}