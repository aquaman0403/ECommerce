using ECommerce.Domain.Common;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Domain.Entities;

[Index(nameof(Slug), IsUnique = true)]
public class Category : AuditableEntity<Guid>
{
    public Guid? ParentId { get; set; }

    [Required]
    [MaxLength(128)]
    public string Name { get; set; } = string.Empty;


    [Required]
    [MaxLength(255)]
    [Unicode(false)]
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }

    [MaxLength(512)]
    public string? ImageUrl { get; set; }
    public bool IsPublished { get; set; } = false;
    public bool IsDeleted { get; set; } = false;
    public int DisplayOrder { get; set; } = 0;

    public virtual Category? Parent { get; set; }
    public virtual ICollection<Category> SubCategories { get; set; } = new List<Category>();
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}