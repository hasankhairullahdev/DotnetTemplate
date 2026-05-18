using DotnetTemplate.Application.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DotnetTemplate.Application.Behaviors;

/// <summary>
/// MediatR Pipeline Behavior untuk caching
/// Menggunakan attribute-based caching
/// </summary>
public class CachingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : ICacheableRequest<TResponse>
    where TResponse : class
{
    private readonly ICacheService _cacheService;
    private readonly ILogger<CachingBehavior<TRequest, TResponse>> _logger;

    public CachingBehavior(
        ICacheService cacheService,
        ILogger<CachingBehavior<TRequest, TResponse>> logger)
    {
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // Generate cache key
        var cacheKey = request.CacheKey;

        // Try to get from cache
        var cachedResponse = await _cacheService.GetAsync<TResponse>(cacheKey, cancellationToken);

        if (cachedResponse != null)
        {
            _logger.LogInformation("Returning cached response for key: {CacheKey}", cacheKey);
            return cachedResponse;
        }

        // If not in cache, execute the request
        _logger.LogInformation("Cache miss for key: {CacheKey}, executing request", cacheKey);
        var response = await next();

        // Cache the response
        if (response != null)
        {
            await _cacheService.SetAsync(
                cacheKey,
                response,
                request.CacheExpiration,
                cancellationToken);
            
            _logger.LogInformation("Cached response with key: {CacheKey}", cacheKey);
        }

        return response;
    }
}

/// <summary>
/// Interface untuk request yang bisa di-cache
/// </summary>
public interface ICacheableRequest<out TResponse> : IRequest<TResponse>
{
    string CacheKey { get; }
    TimeSpan CacheExpiration { get; }
}

// Made with Bob