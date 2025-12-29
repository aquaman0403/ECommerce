namespace ECommerce.Domain.Interfaces;

public interface IReviewRepository : IGenericRepository<Entities.Review>
{
    /// <summary>
    /// Lấy reviews của product (không bị ẩn)
    /// </summary>
    Task<IReadOnlyList<Entities.Review>> GetByProductIdAsync(Guid productId);

    /// <summary>
    /// Lấy reviews của user
    /// </summary>
    Task<IReadOnlyList<Entities.Review>> GetByUserIdAsync(Guid userId);

    /// <summary>
    /// Kiểm tra user đã review product này chưa
    /// </summary>
    Task<bool> HasUserReviewedAsync(Guid userId, Guid productId);

    /// <summary>
    /// Lấy review theo user và product
    /// </summary>
    Task<Entities.Review?> GetByUserAndProductAsync(Guid userId, Guid productId);

    /// <summary>
    /// Tính rating trung bình
    /// </summary>
    Task<double> GetAverageRatingAsync(Guid productId);

    /// <summary>
    /// Đếm số reviews
    /// </summary>
    Task<int> GetReviewCountAsync(Guid productId);
}