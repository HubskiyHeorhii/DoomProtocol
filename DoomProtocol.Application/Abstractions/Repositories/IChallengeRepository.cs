using DoomProtocol.Domain.Challenges;

namespace DoomProtocol.Application.Abstractions.Repositories;

public interface IChallengeRepository
{
    Task<Challenge?> GetByIdAsync(Guid id);

    Task AddAsync(Challenge challenge);

    Task UpdateAsync(Challenge challenge);
}