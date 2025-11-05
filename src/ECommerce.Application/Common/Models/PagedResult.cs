using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Common.Models;

public class PaginationMetadata
{
    public int PageNumber { get; set; }
    public int? PageSize { get; set; }
    public int TotalItems { get; set; }
    public int TotalPages { get; set; }
    public bool HasNextPage { get; set; }
    public bool HasPreviousPage { get; set; }
}

public class PagedResult<T>
{
    public List<T> Data { get; set; }
    public PaginationMetadata Metadata { get; set; }
    
    private PagedResult(List<T> items, int count, int pageNumber, int? pageSize)
    {
        Data = items;
        var totalPages = 1;
        if (pageSize is > 0)
        {
            totalPages = (int)Math.Ceiling(count / (double)pageSize.Value);
        }
        
        Metadata = new PaginationMetadata
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalItems = count,
            TotalPages = totalPages,
            HasPreviousPage = pageNumber > 1,
            HasNextPage = pageSize.HasValue && (pageNumber < totalPages)
        };
    }

    public static async Task<PagedResult<T>> CreateAsync(IQueryable<T> source, int pageNumber, int? pageSize)
    {
        var count = await source.CountAsync();
        List<T> items;
        if (pageSize.HasValue)
        {
            items = await source
                .Skip((pageNumber - 1) * pageSize.Value)
                .Take(pageSize.Value)
                .ToListAsync();
        }
        else
        {
            items = await source.ToListAsync();
            pageNumber = 1;
        }
        return new PagedResult<T>(items, count, pageNumber, pageSize);
    }
}