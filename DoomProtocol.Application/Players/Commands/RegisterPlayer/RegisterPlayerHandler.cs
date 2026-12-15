using DoomProtocol.Application.Abstractions.Repositories;
using DoomProtocol.Application.Abstractions.Persistence;
using DoomProtocol.Application.Common.Events;
using DoomProtocol.Application.Players.DTOs;
using DoomProtocol.Application.Players.Mapping;
using DoomProtocol.Domain.Players;

namespace DoomProtocol.Application.Players.Commands.RegisterPlayer;

public class RegisterPlayerHandler
{
    private readonly IPlayerRepository _playerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDomainEventDispatcher _eventDispatcher;

    public RegisterPlayerHandler(
        IPlayerRepository playerRepository,
        IUnitOfWork unitOfWork,
        IDomainEventDispatcher eventDispatcher)
    {
        _playerRepository = playerRepository;
        _unitOfWork = unitOfWork;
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
        await _unitOfWork.SaveChangesAsync();

        await _eventDispatcher.DispatchAsync(player.DomainEvents);
        player.ClearDomainEvents();

        return PlayerMapper.ToDto(player);
    }
}
