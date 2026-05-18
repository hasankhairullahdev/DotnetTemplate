using DotnetTemplate.Application.Common;
using DotnetTemplate.Application.DTOs;
using MediatR;

namespace DotnetTemplate.Application.Commands.Products;

/// <summary>
/// Command untuk update product
/// </summary>
public class UpdateProductCommand : IRequest<Result<ProductDto>>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Sku { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; }
    public Guid CategoryId { get; set; }
}

// Made with Bob