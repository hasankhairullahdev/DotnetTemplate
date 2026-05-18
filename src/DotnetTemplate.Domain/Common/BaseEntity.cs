namespace DotnetTemplate.Domain.Common;

/// <summary>
/// Base class untuk semua entity dengan audit trail dan soft delete support
/// </summary>
public abstract class BaseEntity : IAuditableEntity, ISoftDeletable
{
    /// <summary>
    /// Primary key untuk entity
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// User ID yang membuat entity
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// Tanggal dan waktu entity dibuat
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// User ID yang terakhir mengubah entity
    /// </summary>
    public string? ModifiedBy { get; set; }

    /// <summary>
    /// Tanggal dan waktu entity terakhir diubah
    /// </summary>
    public DateTime? ModifiedAt { get; set; }

    /// <summary>
    /// Menandakan apakah entity sudah dihapus (soft delete)
    /// </summary>
    public bool IsDeleted { get; set; }

    /// <summary>
    /// User ID yang menghapus entity
    /// </summary>
    public string? DeletedBy { get; set; }

    /// <summary>
    /// Tanggal dan waktu entity dihapus
    /// </summary>
    public DateTime? DeletedAt { get; set; }

    /// <summary>
    /// Domain events untuk entity ini
    /// </summary>
    private readonly List<IDomainEvent> _domainEvents = new();

    /// <summary>
    /// Collection domain events yang belum di-dispatch
    /// </summary>
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    /// Menambahkan domain event
    /// </summary>
    public void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    /// <summary>
    /// Menghapus domain event
    /// </summary>
    public void RemoveDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Remove(domainEvent);
    }

    /// <summary>
    /// Clear semua domain events
    /// </summary>
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}

// Made with Bob
