using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public sealed class CitizenRepository(MuniDbContext context) : GenericRepository<Citizen>(context), ICitizenRepository
{
    public async Task<IReadOnlyList<Citizen>> GetAllAsync() =>
        await Context.Citizens.AsNoTracking()
            .OrderBy(item => item.LastName)
            .ThenBy(item => item.Name)
            .ToListAsync();

    public Task<Citizen?> GetByDniAsync(int dni) =>
        Context.Citizens.FirstOrDefaultAsync(item => item.DNI == dni);

    public Task<bool> ExistsByEmailAsync(string email, int? excludingDni) =>
        Context.Citizens.AnyAsync(
            item => item.Email.ToLower() == email.ToLower() &&
                    (!excludingDni.HasValue || item.DNI != excludingDni.Value));
}
