using DoomProtocol.Application.Abstractions.Repositories;
using DoomProtocol.Application.Abstractions.Persistence;
using DoomProtocol.Application.Abstractions.Caching;
using DoomProtocol.Application.Common.Events;
using DoomProtocol.Application.Common.Time;
using DoomProtocol.Domain.Players;

namespace DoomProtocol.Application.Challenges.Commands.RegisterParticipant;

public class RegisterParticipantHandler
{
    private readonly IPlayerRepository _playerRepository;
    private readonly IChallengeRepository _challengeRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDomainEventDispatcher _eventDispatcher;
    private readonly IUtcClock _clock;
    private readonly IChallengeCache _cache;

    public RegisterParticipantHandler(
        IPlayerRepository playerRepository,
        IChallengeRepository challengeRepository,
        IUnitOfWork unitOfWork,
        IDomainEventDispatcher eventDispatcher,
        IUtcClock clock,
        IChallengeCache cache)
    {
        _playerRepository = playerRepository;
        _challengeRepository = challengeRepository;
        _unitOfWork = unitOfWork;
        _eventDispatcher = eventDispatcher;
        _clock = clock;
        _cache = cache;
    }

    public async Task Handle(RegisterParticipantCommand command)
    {
        var player = await _playerRepository.GetByIdAsync(
            command.PlayerId);

        if (player == null)
            throw new InvalidOperationException("Player not found.");

        if (player.Status != PlayerStatus.Active)
            throw new InvalidOperationException(
                "Only active players can participate.");

        var challenge = await _challengeRepository.GetByIdAsync(
            command.ChallengeId);

        if (challenge == null)
            throw new InvalidOperationException("Challenge not found.");

        challenge.RegisterPlayer(player.Id, _clock.UtcNow);

        await _challengeRepository.UpdateAsync(challenge);
        await _unitOfWork.SaveChangesAsync();

        await _cache.RemoveAsync(command.ChallengeId);

        await _eventDispatcher.DispatchAsync(challenge.DomainEvents);
        challenge.ClearDomainEvents();
    }
}
