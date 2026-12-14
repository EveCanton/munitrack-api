using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class AreaRepository : GenericRepository<Area>, IAreaRepository
{
    public AreaRepository(MuniDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Area>> GetAllAsync()
    {
        return await Context.Areas.AsNoTracking().OrderBy(item => item.Name).ToListAsync();
    }

    public Task<Area?> GetByIdAsync(int id)
    {
        return Context.Areas.FirstOrDefaultAsync(item => item.Id == id);
    }

    public Task<bool> ExistsByNameAsync(string name, int? excludingId)
    {
        return Context.Areas.AnyAsync(
            item => item.Name.ToLower() == name.ToLower() &&
                    (!excludingId.HasValue || item.Id != excludingId.Value));
    }
}
