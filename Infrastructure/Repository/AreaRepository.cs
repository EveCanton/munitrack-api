using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public sealed class AreaRepository(MuniDbContext context) : GenericRepository<Area>(context), IAreaRepository
{
    public async Task<IReadOnlyList<Area>> GetAllAsync() =>
        await Context.Areas.AsNoTracking().OrderBy(item => item.Name).ToListAsync();

    public Task<Area?> GetByIdAsync(int id) =>
        Context.Areas.FirstOrDefaultAsync(item => item.Id == id);

    public Task<bool> ExistsByNameAsync(string name, int? excludingId) =>
        Context.Areas.AnyAsync(
            item => item.Name.ToLower() == name.ToLower() &&
                    (!excludingId.HasValue || item.Id != excludingId.Value));
}
