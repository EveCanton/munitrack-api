using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class CitizenRepository : GenericRepository<Citizen>, ICitizenRepository
{
    public CitizenRepository(MuniDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Citizen>> GetAllAsync()
    {
        return await Context.Citizens.AsNoTracking()
            .OrderBy(item => item.LastName)
            .ThenBy(item => item.Name)
            .ToListAsync();
    }

    public Task<Citizen?> GetByDniAsync(int dni)
    {
        return Context.Citizens.FirstOrDefaultAsync(item => item.DNI == dni);
    }

    public Task<bool> ExistsByEmailAsync(string email, int? excludingDni)
    {
        return Context.Citizens.AnyAsync(
            item => item.Email.ToLower() == email.ToLower() &&
                    (!excludingDni.HasValue || item.DNI != excludingDni.Value));
    }
}
