namespace DotnetTemplate.Domain.Common;

/// <summary>
/// Interface untuk entity yang mendukung soft delete
/// </summary>
public interface ISoftDeletable
{
    /// <summary>
    /// Menandakan apakah entity sudah dihapus (soft delete)
    /// </summary>
    bool IsDeleted { get; set; }

    /// <summary>
    /// User ID yang menghapus entity
    /// </summary>
    string? DeletedBy { get; set; }

    /// <summary>
    /// Tanggal dan waktu entity dihapus
    /// </summary>
    DateTime? DeletedAt { get; set; }
}

// Made with Bob
