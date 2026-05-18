using DotnetTemplate.Application.Common;
using DotnetTemplate.Application.Interfaces;
using DotnetTemplate.Domain.Interfaces;
using MediatR;

namespace DotnetTemplate.Application.Commands.Products;

/// <summary>
/// Handler untuk DeleteProductCommand
/// </summary>
public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;

    public DeleteProductCommandHandler(IUnitOfWork unitOfWork, ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<Result> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        // Get existing product
        var product = await _unitOfWork.Repository<Domain.Entities.Product>()
            .GetByIdAsync(request.Id, cancellationToken);

        if (product == null)
        {
            return Result.Failure("Product not found");
        }

        // Soft delete
        _unitOfWork.Repository<Domain.Entities.Product>().Delete(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Invalidate products list cache
        await _cacheService.RemoveByPatternAsync("products:list:*", cancellationToken);

        return Result.Success("Product deleted successfully");
    }
}

// Made with Bob