using Domain.Entities;

namespace Domain.Interfaces;

public interface IIncidenceRepository : IRepository<Incidence>
{
    Task<IReadOnlyList<Incidence>> GetAllAsync();
    Task<IReadOnlyList<Incidence>> GetByCitizenDniAsync(int dni);
    Task<Incidence?> GetByIdAsync(int id);
    Task<Incidence?> GetByIdAndCitizenDniAsync(int id, int dni);
}
