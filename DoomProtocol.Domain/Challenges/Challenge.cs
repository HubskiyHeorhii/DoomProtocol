using DoomProtocol.Domain.Common.Events;
using DoomProtocol.Domain.Challenges.Events;

namespace DoomProtocol.Domain.Challenges;

public class Challenge
{
    private readonly List<Participation> _participants = new();
    private readonly List<IDomainEvent> _domainEvents = new();

    public IReadOnlyCollection<IDomainEvent> DomainEvents =>
        _domainEvents.AsReadOnly();

    public Guid Id { get; private set; }

    public string Title { get; private set; }

    public string Description { get; private set; }

    public DateTime RegistrationOpensAt { get; private set; }

    public DateTime StartsAt { get; private set; }

    public DateTime EndsAt { get; private set; }

    public ChallengeStatus Status { get; private set; }

    public IReadOnlyCollection<Participation> Participants =>
        _participants.AsReadOnly();

    private Challenge(
        string title,
        string description,
        DateTime registrationOpensAt,
        DateTime startsAt,
        DateTime endsAt)
    {
        Id = Guid.NewGuid();
        Title = title;
        Description = description;
        RegistrationOpensAt = registrationOpensAt;
        StartsAt = startsAt;
        EndsAt = endsAt;
        Status = ChallengeStatus.Draft;
    }

    private Challenge()
    {
        Title = null!;
        Description = string.Empty;
    }

    public static Challenge Create(
        string title,
        string description,
        DateTime registrationOpensAt,
        DateTime startsAt,
        DateTime endsAt)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException(
                "Challenge title cannot be empty.");

        if (title.Length > 100)
            throw new ArgumentException(
                "Challenge title cannot exceed 100 characters.");

        if (startsAt <= registrationOpensAt ||
            endsAt <= startsAt)
            throw new ArgumentException(
                "Invalid challenge dates.");

        return new Challenge(
            title.Trim(),
            description?.Trim() ?? string.Empty,
            registrationOpensAt,
            startsAt,
            endsAt);
    }

    public void OpenRegistration(DateTime now)
    {
        if (Status != ChallengeStatus.Draft)
            throw new InvalidOperationException(
                "Challenge is not in draft status.");

        if (now < RegistrationOpensAt || now >= StartsAt)
            throw new InvalidOperationException(
                "Registration cannot be opened at this time.");

        Status = ChallengeStatus.RegistrationOpen;
    }

    public void RegisterPlayer(Guid playerId, DateTime now)
    {
        if (Status != ChallengeStatus.RegistrationOpen)
            throw new InvalidOperationException(
                "Registration is not open.");

        if (now < RegistrationOpensAt || now >= StartsAt)
            throw new InvalidOperationException(
                "Registration period has expired.");

        if (_participants.Any(p => p.PlayerId == playerId))
            throw new InvalidOperationException(
                "Player is already registered.");

        var participation = new Participation(playerId);

        _participants.Add(participation);

        AddDomainEvent(new PlayerJoinedChallengeEvent(
            Id,
            playerId,
            participation.JoinedAt));
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

    private void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    public void Start(DateTime now)
    {
        if (Status != ChallengeStatus.RegistrationOpen)
            throw new InvalidOperationException(
                "Challenge cannot be started.");

        if (now < StartsAt || now >= EndsAt)
            throw new InvalidOperationException(
                "Invalid challenge start time.");

        Status = ChallengeStatus.InProgress;
    }

    public void Complete(DateTime now)
    {
        if (Status != ChallengeStatus.InProgress)
            throw new InvalidOperationException(
                "Challenge is not in progress.");

        if (now < EndsAt)
            throw new InvalidOperationException(
                "Challenge cannot be completed yet.");

        Status = ChallengeStatus.Completed;
    }

    public void Cancel()
    {
        if (Status == ChallengeStatus.Completed ||
            Status == ChallengeStatus.Cancelled)
            throw new InvalidOperationException(
                "Challenge cannot be cancelled.");

        Status = ChallengeStatus.Cancelled;
    }
}
