namespace ECommerce.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ICategoryRepository Categories { get; set; }
    IProductRepository Products { get; set; }
    IBrandRepository Brands { get; set; }
    IAttributeRepository Attributes { get; set; }
    IAttributeValueRepository AttributeValues { get; set; }
    ICartRepository Carts { get; set; }
    ISkuRepository Skus { get; set; }
    ICouponRepository Coupons { get; set; }
    IAddressRepository Addresses { get; set; }
    IOrderRepository Orders { get; set; }
    IWishlistRepository Wishlist { get; set; }
    IReviewRepository Reviews { get; set; }
    Task<int> CompleteAsync(CancellationToken cancellationToken = default);
}
