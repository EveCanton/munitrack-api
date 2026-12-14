using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class OperatorRepository : GenericRepository<Operator>, IOperatorRepository
{
    public OperatorRepository(MuniDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Operator>> GetAllAsync()
    {
        return await Context.Operators.AsNoTracking()
            .OrderBy(item => item.LastName)
            .ThenBy(item => item.Name)
            .ToListAsync();
    }

    public Task<Operator?> GetByLegajoAsync(int legajo)
    {
        return Context.Operators.FirstOrDefaultAsync(item => item.NLegajo == legajo);
    }

    public Task<bool> ExistsByDniAsync(int dni, int? excludingLegajo)
    {
        return Context.Operators.AnyAsync(
            item => item.DNI == dni && (!excludingLegajo.HasValue || item.NLegajo != excludingLegajo.Value));
    }

    public Task<bool> ExistsByEmailAsync(string email, int? excludingLegajo)
    {
        return Context.Operators.AnyAsync(
            item => item.Email.ToLower() == email.ToLower() &&
                    (!excludingLegajo.HasValue || item.NLegajo != excludingLegajo.Value));
    }
}
