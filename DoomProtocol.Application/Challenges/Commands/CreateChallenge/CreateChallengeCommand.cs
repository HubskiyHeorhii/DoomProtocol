namespace DoomProtocol.Application.Challenges.Commands.CreateChallenge;

public record CreateChallengeCommand(
    string Title,
    string Description,
    DateTime RegistrationOpensAt,
    DateTime StartsAt,
    DateTime EndsAt);