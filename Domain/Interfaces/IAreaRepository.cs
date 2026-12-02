using Domain.Entities;

namespace Domain.Interfaces;

public interface IAreaRepository : IRepository<Area>
{
    Task<IReadOnlyList<Area>> GetAllAsync();
    Task<Area?> GetByIdAsync(int id);
    Task<bool> ExistsByNameAsync(string name, int? excludingId);
}
