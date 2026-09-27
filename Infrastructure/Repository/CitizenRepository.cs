using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public sealed class CitizenRepository(MuniDbContext context) : ICitizenRepository
{
    public async Task<IReadOnlyList<Citizen>> GetAllAsync(CancellationToken cancellationToken) =>
        await context.Citizens.AsNoTracking()
            .OrderBy(item => item.LastName)
            .ThenBy(item => item.Name)
            .ToListAsync(cancellationToken);

    public Task<Citizen?> GetByDniAsync(int dni, CancellationToken cancellationToken) =>
        context.Citizens.FirstOrDefaultAsync(item => item.DNI == dni, cancellationToken);

    public Task<bool> ExistsByEmailAsync(string email, int? excludingDni, CancellationToken cancellationToken) =>
        context.Citizens.AnyAsync(
            item => item.Email.ToLower() == email.ToLower() &&
                    (!excludingDni.HasValue || item.DNI != excludingDni.Value),
            cancellationToken);

    public async Task AddAsync(Citizen citizen, CancellationToken cancellationToken) =>
        await context.Citizens.AddAsync(citizen, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        context.SaveChangesAsync(cancellationToken);
}
