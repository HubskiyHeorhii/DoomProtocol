using DoomProtocol.Application.Abstractions.Repositories;
using DoomProtocol.Domain.Challenges;
using DoomProtocol.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DoomProtocol.Infrastructure.Repositories;

public class ChallengeRepository : IChallengeRepository
{
    private readonly DoomProtocolDbContext _context;

    public ChallengeRepository(DoomProtocolDbContext context)
    {
        _context = context;
    }

    public async Task<Challenge?> GetByIdAsync(Guid id)
    {
        return await _context.Challenges
            .Include(c => c.Participants)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task AddAsync(Challenge challenge)
    {
        await _context.Challenges.AddAsync(challenge);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Challenge challenge)
    {
        _context.Challenges.Update(challenge);
        await _context.SaveChangesAsync();
    }
}