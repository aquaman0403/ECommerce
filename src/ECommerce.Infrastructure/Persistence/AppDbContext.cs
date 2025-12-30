using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Common;
using ECommerce.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<AppUser, AppRole, Guid>(options), IApplicationDbContext
{
    public DbSet<Address> Addresses { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Domain.Entities.Attribute> Attributes { get; set; }
    public DbSet<AttributeValue> AttributeValues { get; set; }
    public DbSet<Sku> Skus { get; set; }
    public DbSet<SkuValue> SkuValues { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<WishlistItem> WishlistItems { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<PaymentDetails> PaymentDetails { get; set; }
    public DbSet<Brand> Brands { get; set; }
    public DbSet<Coupon> Coupons { get; set; }
    public DbSet<Review> Reviews { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<SkuValue>(e => e.HasKey(sv => new { sv.SkuId, sv.AttributeValueId }));
        builder.Entity<WishlistItem>(e => e.HasKey(wi => new { wi.UserId, wi.ProductId }));
        builder.Entity<WishlistItem>().HasQueryFilter(wi => !wi.IsDeleted);

        // builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        builder.Entity<AppUser>(e => e.ToTable("Users"));
        builder.Entity<AppRole>(e => e.ToTable("Roles"));
        builder.Entity<IdentityUserRole<Guid>>(e => e.ToTable("UserRoles"));
        builder.Entity<IdentityUserClaim<Guid>>(e => e.ToTable("UserClaims"));
        builder.Entity<IdentityUserLogin<Guid>>(e => e.ToTable("UserLogins"));
        builder.Entity<IdentityRoleClaim<Guid>>(e => e.ToTable("RoleClaims"));
        builder.Entity<IdentityUserToken<Guid>>(e => e.ToTable("UserTokens"));
        
        builder.Entity<Category>().HasQueryFilter(c => !c.IsDeleted);
        builder.Entity<Product>().HasQueryFilter(p => !p.IsDeleted);
        builder.Entity<Brand>().HasQueryFilter(b => !b.IsDeleted);
        
        // Matching query filter: Sku filtered when its Product is deleted
        builder.Entity<Sku>().HasQueryFilter(s => !s.Product.IsDeleted);
        
        // Matching query filters for Sku's child entities
        builder.Entity<CartItem>().HasQueryFilter(ci => !ci.Sku.Product.IsDeleted);
        builder.Entity<OrderItem>().HasQueryFilter(oi => !oi.Sku.Product.IsDeleted);
        builder.Entity<SkuValue>().HasQueryFilter(sv => !sv.Sku.Product.IsDeleted);
        
        // Review FK configuration - avoid multiple cascade paths
        builder.Entity<Review>(entity =>
        {
            entity.HasOne(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);
                
            entity.HasOne(r => r.Order)
                .WithMany()
                .HasForeignKey(r => r.OrderId)
                .OnDelete(DeleteBehavior.Restrict);
                
            entity.HasOne(r => r.Product)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasQueryFilter(r => !r.Product.IsDeleted);
        });
        
        // Performance indexes for frequently queried columns
        builder.Entity<Order>().HasIndex(o => o.UserId);
        builder.Entity<Order>().HasIndex(o => o.Status);
        builder.Entity<Order>().HasIndex(o => o.CreatedAt);
        builder.Entity<Order>().HasIndex(o => o.OrderNumber);
        
        builder.Entity<Review>().HasIndex(r => r.ProductId);
        builder.Entity<Review>().HasIndex(r => r.UserId);
        
        builder.Entity<CartItem>().HasIndex(ci => ci.CartId);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        foreach (var entityEntry in ChangeTracker.Entries<IAuditableEntity>())
        {
            switch (entityEntry.State)
            {
                case EntityState.Added:
                    entityEntry.Entity.CreatedAt = DateTime.UtcNow;
                    break;
                case EntityState.Modified:
                    entityEntry.Entity.UpdatedAt = DateTime.UtcNow;
                    break;
            }
        }
        
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }
}