using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public sealed class IncidenceRepository(MuniDbContext context) : IIncidenceRepository
{
    public async Task<IReadOnlyList<Incidence>> GetAllAsync(CancellationToken cancellationToken) =>
        await Query().AsNoTracking().OrderByDescending(item => item.Date).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Incidence>> GetByCitizenDniAsync(
        int dni,
        CancellationToken cancellationToken) =>
        await Query().AsNoTracking()
            .Where(item => item.CitizenDni == dni)
            .OrderByDescending(item => item.Date)
            .ToListAsync(cancellationToken);

    public Task<Incidence?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        Query().FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

    public Task<Incidence?> GetByIdAndCitizenDniAsync(
        int id,
        int dni,
        CancellationToken cancellationToken) =>
        Query().AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id && item.CitizenDni == dni, cancellationToken);

    public async Task AddAsync(Incidence incidence, CancellationToken cancellationToken) =>
        await context.Incidences.AddAsync(incidence, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        context.SaveChangesAsync(cancellationToken);

    private IQueryable<Incidence> Query() => context.Incidences
        .IgnoreQueryFilters()
        .Where(item => !item.IsDeleted)
        .Include(item => item.Citizen)
        .Include(item => item.Operator)
        .Include(item => item.Area);
}
