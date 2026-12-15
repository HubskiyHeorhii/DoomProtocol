using DoomProtocol.Application.Abstractions.Repositories;
using DoomProtocol.Application.Abstractions.Persistence;
using DoomProtocol.Application.Players.DTOs;
using DoomProtocol.Application.Players.Mapping;
using DoomProtocol.Domain.Players;

namespace DoomProtocol.Application.Players.Commands.ChangePlayerNickname;

public class ChangePlayerNicknameHandler
{
    private readonly IPlayerRepository _playerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ChangePlayerNicknameHandler(
        IPlayerRepository playerRepository,
        IUnitOfWork unitOfWork)
    {
        _playerRepository = playerRepository;
        _unitOfWork = unitOfWork;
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
        await _unitOfWork.SaveChangesAsync();

        return PlayerMapper.ToDto(player);
    }
}
