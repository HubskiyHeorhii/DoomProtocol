using DoomProtocol.Application.Common.Events;
using DoomProtocol.Domain.Players.Events;

namespace DoomProtocol.Application.Players.EventHandlers;

public class PlayerRegisteredEventHandler
    : IDomainEventHandler<PlayerRegisteredEvent>
{
    public Task Handle(PlayerRegisteredEvent domainEvent)
    {
        Console.WriteLine(
            $"[DOMAIN EVENT] Player registered: " +
            $"{domainEvent.Nickname} (ID: {domainEvent.PlayerId})");

        return Task.CompletedTask;
    }
}
