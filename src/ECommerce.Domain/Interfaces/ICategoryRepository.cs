using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Interfaces;

public interface ICategoryRepository : IGenericRepository<Category>
{
    Task<IEnumerable<Category>> GetRootCategoriesAsync();
    Task<IEnumerable<Category>> GetSubCategoriesAsync(Guid parentId);
    Task<Category?> GetCategoryWithSubCategoriesAsync(Guid id);
    Task<Category?> GetCategoryWithSubCategoriesAsync(string slug);
    Task<bool> IsNameUniqueAsync(string name, Guid? excludeId = null);
}