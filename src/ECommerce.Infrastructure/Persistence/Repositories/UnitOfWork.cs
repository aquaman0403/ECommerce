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