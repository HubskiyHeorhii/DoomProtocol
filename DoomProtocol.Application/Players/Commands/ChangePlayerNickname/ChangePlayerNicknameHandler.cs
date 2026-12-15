using DoomProtocol.Application.Abstractions.Repositories;
using DoomProtocol.Application.Players.DTOs;
using DoomProtocol.Domain.Players;

namespace DoomProtocol.Application.Players.Commands.ChangePlayerNickname;

public class ChangePlayerNicknameHandler
{
    private readonly IPlayerRepository _playerRepository;

    public ChangePlayerNicknameHandler(
        IPlayerRepository playerRepository)
    {
        _playerRepository = playerRepository;
    }

    public async Task<PlayerDto> Handle(
        ChangePlayerNicknameCommand command)
    {
        var player = await _playerRepository.GetByIdAsync(
            command.PlayerId);

        if (player == null)
            throw new InvalidOperationException(
                "Player not found.");

        var nickname = PlayerNickname.Create(
            command.NewNickname);

        player.ChangeNickname(nickname);

        await _playerRepository.UpdateAsync(player);

        return new PlayerDto
        {
            Id = player.Id,
            Nickname = player.Nickname.Value,
            Status = player.Status,
            CreatedAt = player.CreatedAt
        };
    }
}