using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public sealed class OperatorRepository(MuniDbContext context) : IOperatorRepository
{
    public async Task<IReadOnlyList<Operator>> GetAllAsync(CancellationToken cancellationToken) =>
        await context.Operators.AsNoTracking()
            .OrderBy(item => item.LastName)
            .ThenBy(item => item.Name)
            .ToListAsync(cancellationToken);

    public Task<Operator?> GetByLegajoAsync(int legajo, CancellationToken cancellationToken) =>
        context.Operators.FirstOrDefaultAsync(item => item.NLegajo == legajo, cancellationToken);

    public Task<bool> ExistsByDniAsync(int dni, int? excludingLegajo, CancellationToken cancellationToken) =>
        context.Operators.AnyAsync(
            item => item.DNI == dni && (!excludingLegajo.HasValue || item.NLegajo != excludingLegajo.Value),
            cancellationToken);

    public Task<bool> ExistsByEmailAsync(string email, int? excludingLegajo, CancellationToken cancellationToken) =>
        context.Operators.AnyAsync(
            item => item.Email.ToLower() == email.ToLower() &&
                    (!excludingLegajo.HasValue || item.NLegajo != excludingLegajo.Value),
            cancellationToken);

    public async Task AddAsync(Operator operatorEntity, CancellationToken cancellationToken) =>
        await context.Operators.AddAsync(operatorEntity, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        context.SaveChangesAsync(cancellationToken);
}
