using DoomProtocol.Domain.Challenges;

namespace DoomProtocol.Application.Challenges.DTOs;

public class ChallengeDto
{
    public Guid Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public ChallengeStatus Status { get; init; }

    public DateTime StartsAt { get; init; }

    public DateTime EndsAt { get; init; }

    public int ParticipantsCount { get; init; }
}