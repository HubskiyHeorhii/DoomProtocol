using DoomProtocol.Application.Abstractions.Persistence;
using DoomProtocol.Infrastructure.Persistence;

namespace DoomProtocol.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly DoomProtocolDbContext _context;

    public UnitOfWork(DoomProtocolDbContext context)
    {
        _context = context;
    }

    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
