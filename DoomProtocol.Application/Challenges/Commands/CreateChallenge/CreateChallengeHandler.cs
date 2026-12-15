using DoomProtocol.Application.Abstractions.Repositories;
using DoomProtocol.Application.Challenges.DTOs;
using DoomProtocol.Domain.Challenges;

namespace DoomProtocol.Application.Challenges.Commands.CreateChallenge;

public class CreateChallengeHandler
{
    private readonly IChallengeRepository _challengeRepository;

    public CreateChallengeHandler(
        IChallengeRepository challengeRepository)
    {
        _challengeRepository = challengeRepository;
    }

    public async Task<ChallengeDto> Handle(
        CreateChallengeCommand command)
    {
        var challenge = Challenge.Create(
            command.Title,
            command.Description,
            command.RegistrationOpensAt,
            command.StartsAt,
            command.EndsAt);

        await _challengeRepository.AddAsync(challenge);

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