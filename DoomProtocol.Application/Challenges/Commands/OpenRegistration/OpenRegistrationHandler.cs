using DoomProtocol.Application.Abstractions.Repositories;

namespace DoomProtocol.Application.Challenges.Commands.OpenRegistration;

public class OpenRegistrationHandler
{
    private readonly IChallengeRepository _challengeRepository;

    public OpenRegistrationHandler(
        IChallengeRepository challengeRepository)
    {
        _challengeRepository = challengeRepository;
    }

    public async Task Handle(OpenRegistrationCommand command)
    {
        var challenge = await _challengeRepository.GetByIdAsync(
            command.ChallengeId);

        if (challenge is null)
            throw new InvalidOperationException(
                "Challenge not found.");

        challenge.OpenRegistration(DateTime.UtcNow);

        await _challengeRepository.UpdateAsync(challenge);
    }
}