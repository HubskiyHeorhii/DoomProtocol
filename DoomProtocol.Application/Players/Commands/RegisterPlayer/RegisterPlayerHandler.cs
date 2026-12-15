using DoomProtocol.Application.Abstractions.Repositories;
using DoomProtocol.Application.Common.Events;
using DoomProtocol.Application.Players.DTOs;
using DoomProtocol.Domain.Players;

namespace DoomProtocol.Application.Players.Commands.RegisterPlayer;

public class RegisterPlayerHandler
{
    private readonly IPlayerRepository _playerRepository;
    private readonly IDomainEventDispatcher _eventDispatcher;

    public RegisterPlayerHandler(
        IPlayerRepository playerRepository,
        IDomainEventDispatcher eventDispatcher)
    {
        _playerRepository = playerRepository;
        _eventDispatcher = eventDispatcher;
    }

    public async Task<PlayerDto> Handle(RegisterPlayerCommand command)
    {
        var nickname = PlayerNickname.Create(command.Nickname);

        if (await _playerRepository.ExistsByNicknameAsync(nickname.Value))
        {
            throw new InvalidOperationException(
                "Гравець із таким нікнеймом уже існує.");
        }

        var player = Player.Register(nickname);

        await _playerRepository.AddAsync(player);

        await _eventDispatcher.DispatchAsync(player.DomainEvents);

        player.ClearDomainEvents();

        return new PlayerDto
        {
            Id = player.Id,
            Nickname = player.Nickname.Value,
            Status = player.Status,
            CreatedAt = player.CreatedAt
        };
    }
}
