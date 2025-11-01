using Dogs.DAL.Context;

namespace Dogs.DAL.Repositories;

public class UnitOfWork : IUnitOfWork, IDisposable
{
    private readonly DogsDbContext _context;

    public IDogRepository Dogs { get; }

    public UnitOfWork(DogsDbContext context, IDogRepository dogRepository)
    {
        _context = context;
        Dogs = dogRepository;
    }

    public async Task<int> SaveAsync()
        => await _context.SaveChangesAsync();

    public void Dispose()
        => _context.Dispose();
}
