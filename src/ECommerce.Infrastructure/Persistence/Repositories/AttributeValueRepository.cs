using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class AttributeValueRepository(AppDbContext context)
    : GenericRepository<AttributeValue>(context), IAttributeValueRepository
{
}