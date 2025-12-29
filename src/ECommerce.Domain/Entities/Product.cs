using ECommerce.Domain.Common;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Domain.Entities;

[Index(nameof(Slug), IsUnique = true)]
public class Product : AuditableEntity<Guid>
{
    public Guid CategoryId { get; set; }

    [Required]
    [MaxLength(256)]
    public string Name { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string? LongDescription { get; set; }

    [Required]
    [MaxLength(255)]
    [Unicode(false)]
    public string Slug { get; set; } = string.Empty;

    [MaxLength(512)]
    public string Summary { get; set; } = string.Empty;

    [MaxLength(512)]
    public string? CoverImageUrl { get; set; }
    public Guid? BrandId { get; set; }
    public bool IsPublished { get; set; } = false;
    public bool IsFeatured { get; set; } = false;
    public bool IsDeleted { get; set; } = false;

    public virtual Category Category { get; set; } = null!;
    public virtual Brand? Brand { get; set; }
    public virtual ICollection<Sku> Skus { get; set; } = new List<Sku>();
    public virtual ICollection<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
}