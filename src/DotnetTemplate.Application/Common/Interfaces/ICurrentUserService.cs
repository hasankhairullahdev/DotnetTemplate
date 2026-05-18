namespace DotnetTemplate.Application.Common.Interfaces;

/// <summary>
/// Service untuk mendapatkan informasi user yang sedang login
/// </summary>
public interface ICurrentUserService
{
    /// <summary>
    /// User ID dari user yang sedang login
    /// </summary>
    string? UserId { get; }

    /// <summary>
    /// Username dari user yang sedang login
    /// </summary>
    string? UserName { get; }

    /// <summary>
    /// Email dari user yang sedang login
    /// </summary>
    string? Email { get; }

    /// <summary>
    /// Roles dari user yang sedang login
    /// </summary>
    IEnumerable<string> Roles { get; }

    /// <summary>
    /// Check apakah user memiliki role tertentu
    /// </summary>
    bool IsInRole(string role);

    /// <summary>
    /// Check apakah user authenticated
    /// </summary>
    bool IsAuthenticated { get; }
}

// Made with Bob