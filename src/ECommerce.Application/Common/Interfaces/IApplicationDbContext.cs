using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    // --- Các DbSet từ AppDbContext ---
    DbSet<Address> Addresses { get; }
    DbSet<Category> Categories { get; }
    DbSet<Product> Products { get; }
    DbSet<Domain.Entities.Attribute> Attributes { get; }
    DbSet<AttributeValue> AttributeValues { get; }
    DbSet<Sku> Skus { get; }
    DbSet<SkuValue> SkuValues { get; }
    DbSet<Cart> Carts { get; }
    DbSet<CartItem> CartItems { get; }
    DbSet<WishlistItem> WishlistItems { get; }
    DbSet<Order> Orders { get; }
    DbSet<OrderItem> OrderItems { get; }
    DbSet<PaymentDetails> PaymentDetails { get; }
    DbSet<Brand> Brands { get; }
    DbSet<Coupon> Coupons { get; }
    DbSet<Review> Reviews { get; }

    // --- DbSet từ IdentityDbContext (cần cho Login/Register) ---
    // AppDbContext kế thừa IdentityDbContext, 
    // nên nó cũng có DbSet<AppUser> tên là Users.
    // Chúng ta cần nó ở đây để cập nhật RefreshToken trên AppUser.
    DbSet<AppUser> Users { get; }

    // --- Phương thức lưu thay đổi ---
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}