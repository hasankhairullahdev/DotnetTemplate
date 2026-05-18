using System.Text.Json;
using DotnetTemplate.Application.Interfaces;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace DotnetTemplate.Infrastructure.Services;

/// <summary>
/// Redis implementation of cache service
/// </summary>
public class RedisCacheService : ICacheService
{
    private readonly IConnectionMultiplexer? _redis;
    private readonly IDatabase? _database;
    private readonly ILogger<RedisCacheService> _logger;
    private readonly TimeSpan _defaultExpiration = TimeSpan.FromMinutes(30);
    private readonly bool _isRedisAvailable;

    public RedisCacheService(
        IConnectionMultiplexer? redis,
        ILogger<RedisCacheService> logger)
    {
        _redis = redis;
        _logger = logger;
        
        // Check if Redis is available and connected
        _isRedisAvailable = redis != null && redis.IsConnected;
        
        if (_isRedisAvailable)
        {
            _database = redis!.GetDatabase();
            _logger.LogInformation("Redis cache service initialized successfully");
        }
        else
        {
            _logger.LogWarning("Redis is not available. Cache operations will be skipped.");
        }
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default) where T : class
    {
        if (!_isRedisAvailable || _database == null)
        {
            _logger.LogDebug("Redis not available, skipping cache get for key: {Key}", key);
            return null;
        }

        try
        {
            var value = await _database.StringGetAsync(key);
            
            if (!value.HasValue)
            {
                _logger.LogDebug("Cache miss for key: {Key}", key);
                return null;
            }

            _logger.LogDebug("Cache hit for key: {Key}", key);
            return JsonSerializer.Deserialize<T>((string)value!);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting cache for key: {Key}", key);
            return null;
        }
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default) where T : class
    {
        if (!_isRedisAvailable || _database == null)
        {
            _logger.LogDebug("Redis not available, skipping cache set for key: {Key}", key);
            return;
        }

        try
        {
            var serializedValue = JsonSerializer.Serialize(value);
            var expirationTime = expiration ?? _defaultExpiration;

            await _database.StringSetAsync(key, serializedValue, expirationTime);
            
            _logger.LogDebug("Cache set for key: {Key} with expiration: {Expiration}", key, expirationTime);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting cache for key: {Key}", key);
        }
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        if (!_isRedisAvailable || _database == null)
        {
            _logger.LogDebug("Redis not available, skipping cache remove for key: {Key}", key);
            return;
        }

        try
        {
            await _database.KeyDeleteAsync(key);
            _logger.LogDebug("Cache removed for key: {Key}", key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing cache for key: {Key}", key);
        }
    }

    public async Task RemoveByPatternAsync(string pattern, CancellationToken cancellationToken = default)
    {
        if (!_isRedisAvailable || _redis == null || _database == null)
        {
            _logger.LogDebug("Redis not available, skipping cache remove by pattern: {Pattern}", pattern);
            return;
        }

        try
        {
            var endpoints = _redis.GetEndPoints();
            var server = _redis.GetServer(endpoints.First());
            
            var keys = server.Keys(pattern: pattern).ToArray();
            
            if (keys.Length > 0)
            {
                await _database.KeyDeleteAsync(keys);
                _logger.LogDebug("Cache removed for pattern: {Pattern}, count: {Count}", pattern, keys.Length);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing cache by pattern: {Pattern}", pattern);
        }
    }

    public async Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default)
    {
        if (!_isRedisAvailable || _database == null)
        {
            _logger.LogDebug("Redis not available, skipping cache exists check for key: {Key}", key);
            return false;
        }

        try
        {
            return await _database.KeyExistsAsync(key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking cache existence for key: {Key}", key);
            return false;
        }
    }
}

// Made with Bob
