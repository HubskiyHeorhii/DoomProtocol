using DoomProtocol.Domain.Players;

namespace DoomProtocol.Application.Abstractions.Repositories;

public interface IPlayerRepository
{
    Task<Player?> GetByIdAsync(Guid id);

    Task AddAsync(Player player);

    Task UpdateAsync(Player player);
    Task<bool> ExistsByNicknameAsync(string nickname);
}
