using DoomProtocol.Application.Abstractions.Repositories;
using DoomProtocol.Domain.Players;
using DoomProtocol.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DoomProtocol.Infrastructure.Repositories;

public class PlayerRepository : IPlayerRepository
{
    private readonly DoomProtocolDbContext _context;

    public PlayerRepository(DoomProtocolDbContext context)
    {
        _context = context;
    }

    public async Task<Player?> GetByIdAsync(Guid id)
    {
        return await _context.Players
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task AddAsync(Player player)
    {
        await _context.Players.AddAsync(player);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Player player)
    {
        _context.Players.Update(player);
        await _context.SaveChangesAsync();
    }
    public async Task<bool> ExistsByNicknameAsync(string nickname)
    {
    var playerNickname = PlayerNickname.Create(nickname);

    return await _context.Players
        .AnyAsync(p => p.Nickname == playerNickname);
    }
}
