using Domain.Entities;

namespace Domain.Interfaces;

public interface IOperatorRepository
{
    Task<IReadOnlyList<Operator>> GetAllAsync(CancellationToken cancellationToken);
    Task<Operator?> GetByLegajoAsync(int legajo, CancellationToken cancellationToken);
    Task<bool> ExistsByDniAsync(int dni, int? excludingLegajo, CancellationToken cancellationToken);
    Task<bool> ExistsByEmailAsync(string email, int? excludingLegajo, CancellationToken cancellationToken);
    Task AddAsync(Operator operatorEntity, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
