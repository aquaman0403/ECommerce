using ECommerce.Domain.Interfaces;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class AttributeRepository(AppDbContext context)
    : GenericRepository<Domain.Entities.Attribute>(context), IAttributeRepository
{
}