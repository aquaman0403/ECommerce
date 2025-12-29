using System.ComponentModel.DataAnnotations;
using ECommerce.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Domain.Entities;

public class AppUser : IdentityUser<Guid>
{
    [Required]
    [MaxLength(150)]
    public required string FirstName { get; set; }

    [Required]
    [MaxLength(150)]
    public required string LastName { get; set; }

    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }
    public bool IsActive { get; set; }

    [MaxLength(255)]
    public string? Avatar { get; set; }

    public DateOnly? DateOfBirth { get; set; }
    public Gender? Gender { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginDate { get; set; }

    public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    public virtual Cart? Cart { get; set; }
    public virtual ICollection<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();
    public virtual ICollection<UserCoupon> UserCoupons { get; set; } = new List<UserCoupon>();
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public string GetFullName()
    {
        return FirstName + " " + LastName;
    }
}