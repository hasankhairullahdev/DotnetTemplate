using AutoMapper;
using DotnetTemplate.Application.Common;
using DotnetTemplate.Application.DTOs;
using DotnetTemplate.Application.Interfaces;
using DotnetTemplate.Domain.Entities;
using DotnetTemplate.Domain.Interfaces;
using MediatR;

namespace DotnetTemplate.Application.Commands.Products;

/// <summary>
/// Handler untuk CreateProductCommand
/// </summary>
public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Result<ProductDto>>
{
    private readonly IRepository<Product> _productRepository;
    private readonly IRepository<Category> _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICacheService _cacheService;

    public CreateProductCommandHandler(
        IRepository<Product> productRepository,
        IRepository<Category> categoryRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICacheService cacheService)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _cacheService = cacheService;
    }

    public async Task<Result<ProductDto>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        // Validasi category exists
        var category = await _categoryRepository.GetByIdAsync(request.CategoryId, cancellationToken);
        if (category == null)
        {
            return Result<ProductDto>.Failure("Category not found");
        }

        // Check SKU uniqueness
        var existingSku = await _productRepository.FirstOrDefaultAsync(
            p => p.Sku == request.Sku && !p.IsDeleted,
            cancellationToken);

        if (existingSku != null)
        {
            return Result<ProductDto>.Failure($"Product with SKU '{request.Sku}' already exists");
        }

        // Create product
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            Sku = request.Sku,
            Price = request.Price,
            Stock = request.Stock,
            ImageUrl = request.ImageUrl,
            IsActive = request.IsActive,
            CategoryId = request.CategoryId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = "system" // TODO: Get from current user context
        };

        await _productRepository.AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Invalidate products list cache
        await _cacheService.RemoveByPatternAsync("products:list:*", cancellationToken);

        // Map to DTO
        var productDto = _mapper.Map<ProductDto>(product);
        productDto.CategoryName = category.Name;

        return Result<ProductDto>.Success(productDto, "Product created successfully");
    }
}

// Made with Bob
