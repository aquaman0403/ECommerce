using Microsoft.AspNetCore.Identity;

namespace ECommerce.Domain.Entities;

public class AppRole : IdentityRole<Guid>
{
    public required string DisplayName { get; set; }
}