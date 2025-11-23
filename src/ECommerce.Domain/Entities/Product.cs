using ECommerce.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Domain.Entities;

public class Product : AuditableEntity<int>
{
    public int CategoryId { get; set; }

    [Required]
    [MaxLength(256)]
    public string Name { get; set; }
    public string? ShortDescription { get; set; }
    public string? LongDescription { get; set; }
    public string Slug { get; set; }

    [MaxLength(512)]
    public string Summary { get; set; }

    [MaxLength(512)]
    public string? CoverImageUrl { get; set; }
    public int? BrandId { get; set; }
    public bool IsPublished { get; set; } = false;
    public bool IsFeatured { get; set; } = false;
    public bool IsDeleted { get; set; } = false;

    public virtual Category Category { get; set; } = null!;
    public virtual Brand? Brand { get; set; }
    public virtual ICollection<Sku> Skus { get; set; } = new List<Sku>();
    public virtual ICollection<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();
}