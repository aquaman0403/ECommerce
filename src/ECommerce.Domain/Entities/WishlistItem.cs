namespace ECommerce.Domain.Entities;

public class WishlistItem
{
    public Guid UserId { get; set; }
    public int ProductId { get; set; }
    public DateTime CreatedAt { get; set; }

    public virtual AppUser User { get; set; } = null!;
    public virtual Product Product { get; set; } = null!;
}