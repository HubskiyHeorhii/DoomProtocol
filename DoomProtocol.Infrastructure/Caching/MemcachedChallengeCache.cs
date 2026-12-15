using DoomProtocol.Application.Abstractions.Caching;
using DoomProtocol.Application.Challenges.DTOs;
using Enyim.Caching;
using Microsoft.Extensions.Logging;

namespace DoomProtocol.Infrastructure.Caching;

public class MemcachedChallengeCache : IChallengeCache
{
    private readonly IMemcachedClient _cache;
    private readonly ILogger<MemcachedChallengeCache> _logger;

    private static readonly TimeSpan CacheDuration =
        TimeSpan.FromSeconds(60);

    public MemcachedChallengeCache(
        IMemcachedClient cache,
        ILogger<MemcachedChallengeCache> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task<ChallengeDto?> GetAsync(Guid challengeId)
    {
        try
        {
            return await _cache.GetValueAsync<ChallengeDto>(
                GetKey(challengeId));
        }
        catch (Exception exception)
        {
            _logger.LogWarning(
                exception,
                "Не вдалося отримати змагання {ChallengeId} з кешу.",
                challengeId);

            return null;
        }
    }

    public async Task SetAsync(
        Guid challengeId,
        ChallengeDto challenge)
    {
        try
        {
            await _cache.SetAsync(
                GetKey(challengeId),
                challenge,
                CacheDuration);
        }
        catch (Exception exception)
        {
            _logger.LogWarning(
                exception,
                "Не вдалося зберегти змагання {ChallengeId} у кеші.",
                challengeId);
        }
    }

    public async Task RemoveAsync(Guid challengeId)
    {
        try
        {
            await _cache.RemoveAsync(GetKey(challengeId));
        }
        catch (Exception exception)
        {
            _logger.LogWarning(
                exception,
                "Не вдалося видалити змагання {ChallengeId} з кешу.",
                challengeId);
        }
    }

    private static string GetKey(Guid challengeId)
        => $"challenge:{challengeId}";
}
