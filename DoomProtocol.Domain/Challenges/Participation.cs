namespace DoomProtocol.Domain.Challenges;

public class Participation
{
    public Guid Id { get; private set; }

    public Guid PlayerId { get; private set; }

    public DateTime JoinedAt { get; private set; }

    internal Participation(Guid playerId)
    {
        if (playerId == Guid.Empty)
            throw new ArgumentException(
                "Player ID cannot be empty.");

        Id = Guid.NewGuid();
        PlayerId = playerId;
        JoinedAt = DateTime.UtcNow;
    }
    private Participation()
    {
    }
}