using DoomProtocol.Application.Challenges.DTOs;
using DoomProtocol.Domain.Challenges;

namespace DoomProtocol.Application.Challenges.Mapping;

public static class ChallengeMapper
{
    public static ChallengeDto ToDto(Challenge challenge)
    {
        return new ChallengeDto
        {
            Id = challenge.Id,
            Title = challenge.Title,
            Description = challenge.Description,
            Status = challenge.Status,
            StartsAt = challenge.StartsAt,
            EndsAt = challenge.EndsAt,
            ParticipantsCount = challenge.Participants.Count
        };
    }
}
