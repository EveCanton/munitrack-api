using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public sealed class IncidenceRepository(MuniDbContext context) : GenericRepository<Incidence>(context), IIncidenceRepository
{
    public async Task<IReadOnlyList<Incidence>> GetAllAsync() =>
        await Query().AsNoTracking().OrderByDescending(item => item.Date).ToListAsync();

    public async Task<IReadOnlyList<Incidence>> GetByCitizenDniAsync(
        int dni) =>
        await Query().AsNoTracking()
            .Where(item => item.CitizenDni == dni)
            .OrderByDescending(item => item.Date)
            .ToListAsync();

    public Task<Incidence?> GetByIdAsync(int id) =>
        Query().FirstOrDefaultAsync(item => item.Id == id);

    public Task<Incidence?> GetByIdAndCitizenDniAsync(
        int id,
        int dni) =>
        Query().AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id && item.CitizenDni == dni);


    private IQueryable<Incidence> Query() => Context.Incidences
        .IgnoreQueryFilters()
        .Where(item => !item.IsDeleted)
        .Include(item => item.Citizen)
        .Include(item => item.Operator)
        .Include(item => item.Area);
}
