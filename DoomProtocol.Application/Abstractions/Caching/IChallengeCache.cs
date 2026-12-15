using DoomProtocol.Application.Challenges.DTOs;

namespace DoomProtocol.Application.Abstractions.Caching;

public interface IChallengeCache
{
    Task<ChallengeDto?> GetAsync(Guid challengeId);

    Task SetAsync(Guid challengeId, ChallengeDto challenge);

    Task RemoveAsync(Guid challengeId);
}
