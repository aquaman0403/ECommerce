using ECommerce.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence;

public abstract class AppDbContextInitializer
{
    public static async Task SeedAsync(AppDbContext context)
    {
        var passwordHasher = new PasswordHasher<AppUser>();
        
        // Ensure Admin role exists and get its ID reliably
        var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.NormalizedName == "ADMIN");
        if (adminRole == null)
        {
            adminRole = new AppRole
            {
                Id = Guid.NewGuid(),
                Name = "Admin",
                NormalizedName = "ADMIN",
                DisplayName = "Quản trị viên"
            };
            await context.Roles.AddAsync(adminRole);
            await context.SaveChangesAsync();
        }

        if (!context.Users.Any())
        {
            var userId = Guid.NewGuid();
            var user = new AppUser
            {
                Id = userId,
                FirstName = "VANDUC",
                LastName = "ADMIN",
                Email = "admin@gmail.com",
                NormalizedEmail = "ADMIN@GMAIL.COM",
                UserName = "admin",
                NormalizedUserName = "ADMIN",
                IsActive = true,
                SecurityStamp = Guid.NewGuid().ToString(),
                LockoutEnabled = false,
                CreatedAt = DateTime.Now
            };
            user.PasswordHash = passwordHasher.HashPassword(user, "Admin@123$");
            await context.Users.AddAsync(user);
            
            await context.UserRoles.AddAsync(new IdentityUserRole<Guid>
            {
                RoleId = adminRole.Id,
                UserId = userId
            });
            
            await context.SaveChangesAsync();
        }
    }
}