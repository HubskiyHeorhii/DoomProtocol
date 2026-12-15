using DoomProtocol.Application.Abstractions.Repositories;
using DoomProtocol.Application.Abstractions.Persistence;
using DoomProtocol.Application.Abstractions.Caching;
using DoomProtocol.Application.Common.Time;

namespace DoomProtocol.Application.Challenges.Commands.OpenRegistration;

public class OpenRegistrationHandler
{
    private readonly IChallengeRepository _challengeRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUtcClock _clock;
    private readonly IChallengeCache _cache;

    public OpenRegistrationHandler(
        IChallengeRepository challengeRepository,
        IUnitOfWork unitOfWork,
        IUtcClock clock,
        IChallengeCache cache)
    {
        _challengeRepository = challengeRepository;
        _unitOfWork = unitOfWork;
        _clock = clock;
        _cache = cache;
    }

    public async Task Handle(OpenRegistrationCommand command)
    {
        var challenge = await _challengeRepository.GetByIdAsync(
            command.ChallengeId);

        if (challenge is null)
            throw new InvalidOperationException(
                "Challenge not found.");

        challenge.OpenRegistration(_clock.UtcNow);

        await _challengeRepository.UpdateAsync(challenge);
        await _unitOfWork.SaveChangesAsync();

        await _cache.RemoveAsync(command.ChallengeId);
    }
}
