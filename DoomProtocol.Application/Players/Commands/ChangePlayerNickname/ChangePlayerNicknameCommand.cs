namespace DoomProtocol.Application.Players.Commands.ChangePlayerNickname;

public record ChangePlayerNicknameCommand(
    Guid PlayerId,
    string NewNickname);