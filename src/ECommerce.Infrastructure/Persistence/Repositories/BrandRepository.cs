using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class BrandRepository(AppDbContext context) : GenericRepository<Brand>(context), IBrandRepository
{
}   