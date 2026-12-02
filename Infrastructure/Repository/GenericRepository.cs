using Domain.Interfaces;

namespace Infrastructure.Repository;

public class GenericRepository<T>(MuniDbContext context) : IRepository<T> where T : class
{
    protected MuniDbContext Context { get; } = context;

    public async Task AddAsync(T entity) =>
        await Context.Set<T>().AddAsync(entity);

    public Task SaveChangesAsync() =>
        Context.SaveChangesAsync();
}
