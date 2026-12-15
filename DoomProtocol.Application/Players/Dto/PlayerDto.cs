using DoomProtocol.Domain.Players;

namespace DoomProtocol.Application.Players.DTOs;

public class PlayerDto
{
    public Guid Id { get; init; }

    public string Nickname { get; init; } = string.Empty;

    public PlayerStatus Status { get; init; }

    public DateTime CreatedAt { get; init; }
}