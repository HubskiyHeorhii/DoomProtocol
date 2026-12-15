using DoomProtocol.Domain.Common.Events;
using DoomProtocol.Domain.Players.Events;

namespace DoomProtocol.Domain.Players;

public class Player
{
    private readonly List<IDomainEvent> _domainEvents = new();

    public IReadOnlyCollection<IDomainEvent> DomainEvents =>
        _domainEvents.AsReadOnly();

    public Guid Id { get; private set; }

    public PlayerNickname Nickname { get; private set; }

    public PlayerStatus Status { get; private set; }

    public DateTime CreatedAt { get; private set; }

    private Player(PlayerNickname nickname)
    {
        Id = Guid.NewGuid();
        Nickname = nickname;
        Status = PlayerStatus.Active;
        CreatedAt = DateTime.UtcNow;

        AddDomainEvent(new PlayerRegisteredEvent(
            Id,
            Nickname.Value,
            CreatedAt));
    }

    public static Player Register(PlayerNickname nickname)
    {
        return new Player(nickname);
    }

    private Player()
    {
        Nickname = null!;
    }

    private void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

    public void ChangeNickname(PlayerNickname newNickname)
    {
        Nickname = newNickname;
    }

    public void Deactivate()
    {
        if (Status == PlayerStatus.Blocked)
            throw new InvalidOperationException(
                "Blocked player cannot be deactivated.");

        Status = PlayerStatus.Inactive;
    }

    public void Activate()
    {
        if (Status == PlayerStatus.Blocked)
            throw new InvalidOperationException(
                "Blocked player cannot be activated.");

        Status = PlayerStatus.Active;
    }

    public void Block()
    {
        Status = PlayerStatus.Blocked;
    }
}
