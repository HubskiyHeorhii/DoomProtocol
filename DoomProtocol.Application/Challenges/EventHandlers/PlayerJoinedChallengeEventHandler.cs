using DoomProtocol.Application.Common.Events;
using DoomProtocol.Domain.Challenges.Events;

namespace DoomProtocol.Application.Challenges.EventHandlers;

public class PlayerJoinedChallengeEventHandler
    : IDomainEventHandler<PlayerJoinedChallengeEvent>
{
    public Task Handle(PlayerJoinedChallengeEvent domainEvent)
    {
        Console.WriteLine(
            $"[DOMAIN EVENT] Player {domainEvent.PlayerId} " +
            $"joined challenge {domainEvent.ChallengeId} " +
            $"at {domainEvent.JoinedAt:O}");

        return Task.CompletedTask;
    }
}
