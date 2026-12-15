using DoomProtocol.Domain.Common.Events;

namespace DoomProtocol.Domain.Players.Events;

public sealed record PlayerRegisteredEvent(
    Guid PlayerId,
    string Nickname,
    DateTime RegisteredAt
) : IDomainEvent
{
    public DateTime OccurredOnUtc => RegisteredAt;
}
