using DotnetTemplate.Domain.Common;

namespace DotnetTemplate.Domain.Entities;

/// <summary>
/// Entity untuk kategori produk
/// </summary>
public class Category : BaseEntity
{
    /// <summary>
    /// Nama kategori
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Deskripsi kategori
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Kode kategori (unique)
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Status aktif kategori
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Collection produk dalam kategori ini
    /// </summary>
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}

// Made with Bob
