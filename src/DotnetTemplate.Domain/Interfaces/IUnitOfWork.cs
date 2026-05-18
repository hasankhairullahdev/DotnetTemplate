using DotnetTemplate.Domain.Common;

namespace DotnetTemplate.Domain.Interfaces;

/// <summary>
/// Unit of Work pattern interface untuk transaction management
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// Get repository for entity type
    /// </summary>
    IRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity;

    /// <summary>
    /// Save all changes to database
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Begin database transaction
    /// </summary>
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Commit database transaction
    /// </summary>
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Rollback database transaction
    /// </summary>
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}

// Made with Bob
