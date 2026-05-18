using DotnetTemplate.Application.Common;
using MediatR;

namespace DotnetTemplate.Application.Commands.Products;

/// <summary>
/// Command untuk delete product (soft delete)
/// </summary>
public class DeleteProductCommand : IRequest<Result>
{
    public Guid Id { get; set; }
}

// Made with Bob