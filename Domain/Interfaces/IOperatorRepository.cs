using Domain.Entities;

namespace Domain.Interfaces;

public interface IOperatorRepository : IRepository<Operator>
{
    Task<IReadOnlyList<Operator>> GetAllAsync();
    Task<Operator?> GetByLegajoAsync(int legajo);
    Task<bool> ExistsByDniAsync(int dni, int? excludingLegajo);
    Task<bool> ExistsByEmailAsync(string email, int? excludingLegajo);
}
