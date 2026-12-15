using DoomProtocol.Application.Abstractions.Repositories;
using DoomProtocol.Application.Abstractions.Persistence;
using DoomProtocol.Application.Challenges.DTOs;
using DoomProtocol.Application.Challenges.Mapping;
using DoomProtocol.Domain.Challenges;

namespace DoomProtocol.Application.Challenges.Commands.CreateChallenge;

public class CreateChallengeHandler
{
    private readonly IChallengeRepository _challengeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateChallengeHandler(
        IChallengeRepository challengeRepository,
        IUnitOfWork unitOfWork)
    {
        _challengeRepository = challengeRepository;
        _unitOfWork = unitOfWork;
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
        await _unitOfWork.SaveChangesAsync();

        return ChallengeMapper.ToDto(challenge);
    }
}
