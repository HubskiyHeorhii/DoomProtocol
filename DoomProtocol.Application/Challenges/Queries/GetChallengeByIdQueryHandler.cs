using DoomProtocol.Application.Abstractions.Caching;
using DoomProtocol.Application.Abstractions.Repositories;
using DoomProtocol.Application.Challenges.DTOs;
using DoomProtocol.Application.Challenges.Mapping;

namespace DoomProtocol.Application.Challenges.Queries;

public class GetChallengeByIdQueryHandler
{
    private readonly IChallengeRepository _repository;
    private readonly IChallengeCache _cache;

    public GetChallengeByIdQueryHandler(
        IChallengeRepository repository,
        IChallengeCache cache)
    {
        _repository = repository;
        _cache = cache;
    }

    public async Task<ChallengeDto?> Handle(Guid id)
    {
        var cachedChallenge = await _cache.GetAsync(id);

        if (cachedChallenge is not null)
            return cachedChallenge;

        var challenge = await _repository.GetByIdAsync(id);

        if (challenge is null)
            return null;

        var dto = ChallengeMapper.ToDto(challenge);

        await _cache.SetAsync(id, dto);

        return dto;
    }
}
