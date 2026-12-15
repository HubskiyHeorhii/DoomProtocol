using DoomProtocol.Application.Players.DTOs;
using DoomProtocol.Domain.Players;

namespace DoomProtocol.Application.Players.Mapping;

public static class PlayerMapper
{
    public static PlayerDto ToDto(Player player)
    {
        return new PlayerDto
        {
            Id = player.Id,
            Nickname = player.Nickname.Value,
            Status = player.Status,
            CreatedAt = player.CreatedAt
        };
    }
}
