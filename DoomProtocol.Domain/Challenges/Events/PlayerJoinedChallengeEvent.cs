using DoomProtocol.Domain.Common.Events;

namespace DoomProtocol.Domain.Challenges.Events;

public sealed record PlayerJoinedChallengeEvent(
    Guid ChallengeId,
    Guid PlayerId,
    DateTime JoinedAt
) : IDomainEvent
{
    public DateTime OccurredOnUtc => JoinedAt;
}
