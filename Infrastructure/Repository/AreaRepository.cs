using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public sealed class AreaRepository(MuniDbContext context) : IAreaRepository
{
    public async Task<IReadOnlyList<Area>> GetAllAsync(CancellationToken cancellationToken) =>
        await context.Areas.AsNoTracking().OrderBy(item => item.Name).ToListAsync(cancellationToken);

    public Task<Area?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        context.Areas.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

    public Task<bool> ExistsByNameAsync(string name, int? excludingId, CancellationToken cancellationToken) =>
        context.Areas.AnyAsync(
            item => item.Name.ToLower() == name.ToLower() &&
                    (!excludingId.HasValue || item.Id != excludingId.Value),
            cancellationToken);

    public async Task AddAsync(Area area, CancellationToken cancellationToken) =>
        await context.Areas.AddAsync(area, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        context.SaveChangesAsync(cancellationToken);
}
