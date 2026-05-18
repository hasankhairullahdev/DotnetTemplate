namespace DotnetTemplate.Domain.Common;

/// <summary>
/// Interface untuk entity yang memiliki audit trail
/// </summary>
public interface IAuditableEntity
{
    /// <summary>
    /// User ID yang membuat entity
    /// </summary>
    string CreatedBy { get; set; }

    /// <summary>
    /// Tanggal dan waktu entity dibuat
    /// </summary>
    DateTime CreatedAt { get; set; }

    /// <summary>
    /// User ID yang terakhir mengubah entity
    /// </summary>
    string? ModifiedBy { get; set; }

    /// <summary>
    /// Tanggal dan waktu entity terakhir diubah
    /// </summary>
    DateTime? ModifiedAt { get; set; }
}

// Made with Bob
