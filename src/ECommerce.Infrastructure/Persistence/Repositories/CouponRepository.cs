using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class CouponRepository(AppDbContext context) : GenericRepository<Coupon>(context), ICouponRepository
{
    
}