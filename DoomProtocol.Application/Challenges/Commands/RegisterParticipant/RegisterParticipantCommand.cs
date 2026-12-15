namespace DoomProtocol.Application.Challenges.Commands.RegisterParticipant;

public record RegisterParticipantCommand(
    Guid ChallengeId,
    Guid PlayerId);