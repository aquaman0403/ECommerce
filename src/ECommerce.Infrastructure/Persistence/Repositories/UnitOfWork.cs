using ECommerce.Domain.Interfaces;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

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

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public ICategoryRepository Categories
    {
        get { return _categoryRepository ??= new CategoryRepository(_context); }
        set => _categoryRepository = value;
    }

    public IProductRepository Products
    {
        get { return _productRepository ??= new ProductRepository(_context); }
        set => _productRepository = value;
    }

    public IBrandRepository Brands
    {
        get { return _brandRepository ??= new BrandRepository(_context); }
        set => _brandRepository = value;
    }

    public IAttributeRepository Attributes
    {
        get { return _attributeRepository ??= new AttributeRepository(_context); }
        set => _attributeRepository = value;
    }

    public IAttributeValueRepository AttributeValues
    {
        get { return _attributeValueRepository ??= new AttributeValueRepository(_context); }
        set => _attributeValueRepository = value;
    }

    public ICartRepository Carts
    {
        get { return _cartRepository ??= new CartRepository(_context); }
        set => _cartRepository = value;
    }

    public ISkuRepository Skus
    {
        get { return _skuRepository ??= new SkuRepository(_context); }
        set => _skuRepository = value;
    }

    public ICouponRepository Coupons
    {
        get { return _couponRepository ??= new CouponRepository(_context); }
        set => _couponRepository = value;
    }

    public IAddressRepository Addresses
    {
        get { return _addressRepository ??= new AddressRepository(_context); }
        set => _addressRepository = value;
    }

    public IOrderRepository Orders
    {
        get { return _orderRepository ??= new OrderRepository(_context); }
        set => _orderRepository = value;
    }

    public IWishlistRepository Wishlist
    {
        get { return _wishlistRepository ??= new WishlistRepository(_context); }
        set => _wishlistRepository = value;
    }

    public IReviewRepository Reviews
    {
        get { return _reviewRepository ??= new ReviewRepository(_context); }
        set => _reviewRepository = value;
    }

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }

    public async Task<int> CompleteAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}