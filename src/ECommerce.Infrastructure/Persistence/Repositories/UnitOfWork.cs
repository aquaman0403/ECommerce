using ECommerce.Domain.Interfaces;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    private ICategoryRepository? _categoryRepository;
    private IProductRepository? _productRepository;
    private IBrandRepository? _brandRepository;
    private IAttributeRepository? _attributeRepository;
    private IAttributeValueRepository? _attributeValueRepository;
    private ICartRepository? _cartRepository;
    private ISkuRepository? _skuRepository;
    private ICouponRepository? _couponRepository;
    private IAddressRepository? _addressRepository;
    private IOrderRepository? _orderRepository;
    private IWishlistRepository? _wishlistRepository;
    private IReviewRepository? _reviewRepository;

    public ICategoryRepository Categories
    {
        get { return _categoryRepository ??= new CategoryRepository(context); }
        set => _categoryRepository = value;
    }

    public IProductRepository Products
    {
        get { return _productRepository ??= new ProductRepository(context); }
        set => _productRepository = value;
    }

    public IBrandRepository Brands
    {
        get { return _brandRepository ??= new BrandRepository(context); }
        set => _brandRepository = value;
    }

    public IAttributeRepository Attributes
    {
        get { return _attributeRepository ??= new AttributeRepository(context); }
        set => _attributeRepository = value;
    }

    public IAttributeValueRepository AttributeValues
    {
        get { return _attributeValueRepository ??= new AttributeValueRepository(context); }
        set => _attributeValueRepository = value;
    }

    public ICartRepository Carts
    {
        get { return _cartRepository ??= new CartRepository(context); }
        set => _cartRepository = value;
    }

    public ISkuRepository Skus
    {
        get { return _skuRepository ??= new SkuRepository(context); }
        set => _skuRepository = value;
    }

    public ICouponRepository Coupons
    {
        get { return _couponRepository ??= new CouponRepository(context); }
        set => _couponRepository = value;
    }

    public IAddressRepository Addresses
    {
        get { return _addressRepository ??= new AddressRepository(context); }
        set => _addressRepository = value;
    }

    public IOrderRepository Orders
    {
        get { return _orderRepository ??= new OrderRepository(context); }
        set => _orderRepository = value;
    }

    public IWishlistRepository Wishlist
    {
        get { return _wishlistRepository ??= new WishlistRepository(context); }
        set => _wishlistRepository = value;
    }

    public IReviewRepository Reviews
    {
        get { return _reviewRepository ??= new ReviewRepository(context); }
        set => _reviewRepository = value;
    }

    public void Dispose()
    {
        context.Dispose();
        GC.SuppressFinalize(this);
    }

    public async Task<int> CompleteAsync(CancellationToken cancellationToken = default)
    {
        return await context.SaveChangesAsync(cancellationToken);
    }
}