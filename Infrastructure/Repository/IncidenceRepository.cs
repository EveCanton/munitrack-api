using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class IncidenceRepository : GenericRepository<Incidence>, IIncidenceRepository
{
    public IncidenceRepository(MuniDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Incidence>> GetAllAsync()
    {
        return await Query().AsNoTracking().OrderByDescending(item => item.Date).ToListAsync();
    }

    public async Task<IReadOnlyList<Incidence>> GetByCitizenDniAsync(int dni)
    {
        return await Query().AsNoTracking()
            .Where(item => item.CitizenDni == dni)
            .OrderByDescending(item => item.Date)
            .ToListAsync();
    }

    public Task<Incidence?> GetByIdAsync(int id)
    {
        return Query().FirstOrDefaultAsync(item => item.Id == id);
    }

    public Task<Incidence?> GetByIdAndCitizenDniAsync(int id, int dni)
    {
        return Query().AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id && item.CitizenDni == dni);
    }


    private IQueryable<Incidence> Query()
    {
        return Context.Incidences
            .IgnoreQueryFilters()
            .Where(item => !item.IsDeleted)
            .Include(item => item.Citizen)
            .Include(item => item.Operator)
            .Include(item => item.Area);
    }
}
