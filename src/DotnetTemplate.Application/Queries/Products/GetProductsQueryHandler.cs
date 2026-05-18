using AutoMapper;
using DotnetTemplate.Application.Common;
using DotnetTemplate.Application.DTOs;
using DotnetTemplate.Domain.Entities;
using DotnetTemplate.Domain.Interfaces;
using MediatR;

namespace DotnetTemplate.Application.Queries.Products;

/// <summary>
/// Handler untuk GetProductsQuery
/// </summary>
public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, Result<PaginatedList<ProductDto>>>
{
    private readonly IRepository<Product> _productRepository;
    private readonly IMapper _mapper;

    public GetProductsQueryHandler(
        IRepository<Product> productRepository,
        IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<Result<PaginatedList<ProductDto>>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        // Get all products (not deleted)
        var products = await _productRepository.FindAsync(p => !p.IsDeleted, cancellationToken);

        // Apply filters
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.ToLower();
            products = products.Where(p =>
                p.Name.ToLower().Contains(searchTerm) ||
                p.Sku.ToLower().Contains(searchTerm) ||
                (p.Description != null && p.Description.ToLower().Contains(searchTerm)));
        }

        if (request.CategoryId.HasValue)
        {
            products = products.Where(p => p.CategoryId == request.CategoryId.Value);
        }

        if (request.IsActive.HasValue)
        {
            products = products.Where(p => p.IsActive == request.IsActive.Value);
        }

        // Apply sorting
        products = request.SortBy?.ToLower() switch
        {
            "name" => request.SortDescending
                ? products.OrderByDescending(p => p.Name)
                : products.OrderBy(p => p.Name),
            "price" => request.SortDescending
                ? products.OrderByDescending(p => p.Price)
                : products.OrderBy(p => p.Price),
            "stock" => request.SortDescending
                ? products.OrderByDescending(p => p.Stock)
                : products.OrderBy(p => p.Stock),
            "createdat" => request.SortDescending
                ? products.OrderByDescending(p => p.CreatedAt)
                : products.OrderBy(p => p.CreatedAt),
            _ => products.OrderBy(p => p.Name)
        };

        // Map to DTOs
        var productDtos = products.Select(p => _mapper.Map<ProductDto>(p)).ToList();

        // Create paginated list
        var paginatedList = PaginatedList<ProductDto>.Create(
            productDtos,
            request.PageNumber,
            request.PageSize);

        return Result<PaginatedList<ProductDto>>.Success(paginatedList);
    }
}

// Made with Bob
