using Domain.Entities;

namespace Domain.Interfaces;

public interface IIncidenceRepository
{
    Task<IReadOnlyList<Incidence>> GetAllAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<Incidence>> GetByCitizenDniAsync(int dni, CancellationToken cancellationToken);
    Task<Incidence?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<Incidence?> GetByIdAndCitizenDniAsync(int id, int dni, CancellationToken cancellationToken);
    Task AddAsync(Incidence incidence, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
