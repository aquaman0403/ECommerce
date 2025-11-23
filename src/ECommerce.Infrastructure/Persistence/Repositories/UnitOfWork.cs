using ECommerce.Domain.Interfaces;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    
    private ICategoryRepository? _categoryRepository;
    private IProductRepository? _productRepository;
    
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