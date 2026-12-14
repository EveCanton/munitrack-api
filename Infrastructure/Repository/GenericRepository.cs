using Domain.Interfaces;

namespace Infrastructure.Repository;

public class GenericRepository<T> : IRepository<T> where T : class
{
    private readonly MuniDbContext _context;

    public GenericRepository(MuniDbContext context)
    {
        _context = context;
    }

    protected MuniDbContext Context
    {
        get { return _context; }
    }

    public async Task AddAsync(T entity)
    {
        await Context.Set<T>().AddAsync(entity);
    }

    public Task SaveChangesAsync()
    {
        return Context.SaveChangesAsync();
    }
}
