using DotnetTemplate.Application.Behaviors;
using DotnetTemplate.Application.Common;
using DotnetTemplate.Application.DTOs;

namespace DotnetTemplate.Application.Queries.Products;

/// <summary>
/// Query untuk get products dengan pagination
/// Implements ICacheableRequest untuk automatic caching via pipeline behavior
/// </summary>
public class GetProductsQuery : ICacheableRequest<Result<PaginatedList<ProductDto>>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SearchTerm { get; set; }
    public Guid? CategoryId { get; set; }
    public bool? IsActive { get; set; }
    public string? SortBy { get; set; } = "Name";
    public bool SortDescending { get; set; } = false;

    // ICacheableRequest implementation
    public string CacheKey =>
        $"products:list:" +
        $"page:{PageNumber}:" +
        $"size:{PageSize}:" +
        $"search:{SearchTerm ?? "null"}:" +
        $"categoryId:{CategoryId?.ToString() ?? "null"}:" +
        $"isActive:{IsActive?.ToString() ?? "null"}:" +
        $"sortBy:{SortBy ?? "null"}:" +
        $"sortDesc:{SortDescending}";

    public TimeSpan CacheExpiration => TimeSpan.FromMinutes(5);
}

// Made with Bob
