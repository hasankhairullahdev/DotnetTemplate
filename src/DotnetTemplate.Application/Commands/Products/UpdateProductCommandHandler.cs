using AutoMapper;
using DotnetTemplate.Application.Common;
using DotnetTemplate.Application.DTOs;
using DotnetTemplate.Application.Interfaces;
using DotnetTemplate.Domain.Interfaces;
using MediatR;

namespace DotnetTemplate.Application.Commands.Products;

/// <summary>
/// Handler untuk UpdateProductCommand
/// </summary>
public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Result<ProductDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICacheService _cacheService;

    public UpdateProductCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _cacheService = cacheService;
    }

    public async Task<Result<ProductDto>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        // Get existing product
        var product = await _unitOfWork.Repository<Domain.Entities.Product>()
            .GetByIdAsync(request.Id, cancellationToken);

        if (product == null)
        {
            return Result<ProductDto>.Failure("Product not found");
        }

        // Check if SKU is unique (excluding current product)
        var existingProduct = await _unitOfWork.Repository<Domain.Entities.Product>()
            .FindAsync(p => p.Sku == request.Sku && p.Id != request.Id, cancellationToken);

        if (existingProduct.Any())
        {
            return Result<ProductDto>.Failure("SKU already exists");
        }

        // Update product properties
        product.Name = request.Name;
        product.Description = request.Description;
        product.Sku = request.Sku;
        product.Price = request.Price;
        product.Stock = request.Stock;
        product.ImageUrl = request.ImageUrl;
        product.IsActive = request.IsActive;
        product.CategoryId = request.CategoryId;

        // Update in database
        _unitOfWork.Repository<Domain.Entities.Product>().Update(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Invalidate products list cache
        await _cacheService.RemoveByPatternAsync("products:list:*", cancellationToken);

        // Map to DTO
        var productDto = _mapper.Map<ProductDto>(product);

        return Result<ProductDto>.Success(productDto, "Product updated successfully");
    }
}

// Made with Bob