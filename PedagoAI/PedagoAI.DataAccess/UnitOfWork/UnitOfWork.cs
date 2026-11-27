using PedagoAI.DataAccess.Context;

namespace PedagoAI.DataAccess.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly PedagoDbContext _context;

    public UnitOfWork(PedagoDbContext context)
    {
        _context = context;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);

    public ValueTask DisposeAsync()
        => _context.DisposeAsync();
}
