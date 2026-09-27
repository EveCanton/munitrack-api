using Domain.Entities;

namespace Domain.Interfaces;

public interface IAreaRepository
{
    Task<IReadOnlyList<Area>> GetAllAsync(CancellationToken cancellationToken);
    Task<Area?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<bool> ExistsByNameAsync(string name, int? excludingId, CancellationToken cancellationToken);
    Task AddAsync(Area area, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
