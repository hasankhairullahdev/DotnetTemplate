using DotnetTemplate.Domain.Common;

namespace DotnetTemplate.Domain.Entities;

/// <summary>
/// Entity untuk produk
/// </summary>
public class Product : BaseEntity
{
    /// <summary>
    /// Nama produk
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Deskripsi produk
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// SKU (Stock Keeping Unit)
    /// </summary>
    public string Sku { get; set; } = string.Empty;

    /// <summary>
    /// Harga produk
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Stok produk
    /// </summary>
    public int Stock { get; set; }

    /// <summary>
    /// URL gambar produk
    /// </summary>
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Status aktif produk
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// ID kategori
    /// </summary>
    public Guid CategoryId { get; set; }

    /// <summary>
    /// Navigation property ke kategori
    /// </summary>
    public virtual Category Category { get; set; } = null!;
}

// Made with Bob
