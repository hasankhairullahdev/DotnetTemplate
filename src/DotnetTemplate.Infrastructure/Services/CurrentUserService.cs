using System.Security.Claims;
using DotnetTemplate.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;

namespace DotnetTemplate.Infrastructure.Services;

/// <summary>
/// Service untuk mendapatkan informasi user yang sedang login dari HTTP context
/// </summary>
public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    /// <summary>
    /// User ID dari JWT token (sub claim)
    /// </summary>
    public string? UserId => GetClaimValue(ClaimTypes.NameIdentifier) ?? GetClaimValue("sub");

    /// <summary>
    /// Username dari JWT token (preferred_username claim)
    /// </summary>
    public string? UserName => GetClaimValue("preferred_username") ?? GetClaimValue(ClaimTypes.Name);

    /// <summary>
    /// Email dari JWT token (email claim)
    /// </summary>
    public string? Email => GetClaimValue(ClaimTypes.Email) ?? GetClaimValue("email");

    /// <summary>
    /// Roles dari JWT token (realm_access.roles atau role claims)
    /// </summary>
    public IEnumerable<string> Roles
    {
        get
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user == null) return Enumerable.Empty<string>();

            // Get roles from standard role claims
            var roleClaims = user.FindAll(ClaimTypes.Role).Select(c => c.Value);
            
            // Get roles from Keycloak realm_access
            var realmRoles = user.FindAll("realm_access.roles").Select(c => c.Value);
            
            return roleClaims.Concat(realmRoles).Distinct();
        }
    }

    /// <summary>
    /// Check apakah user memiliki role tertentu
    /// </summary>
    public bool IsInRole(string role)
    {
        return Roles.Contains(role, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Check apakah user authenticated
    /// </summary>
    public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

    /// <summary>
    /// Helper method untuk mendapatkan claim value
    /// </summary>
    private string? GetClaimValue(string claimType)
    {
        return _httpContextAccessor.HttpContext?.User?.FindFirst(claimType)?.Value;
    }
}

// Made with Bob