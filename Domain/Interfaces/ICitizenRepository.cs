using Domain.Entities;

namespace Domain.Interfaces;

public interface ICitizenRepository
{
    Task<IReadOnlyList<Citizen>> GetAllAsync(CancellationToken cancellationToken);
    Task<Citizen?> GetByDniAsync(int dni, CancellationToken cancellationToken);
    Task<bool> ExistsByEmailAsync(string email, int? excludingDni, CancellationToken cancellationToken);
    Task AddAsync(Citizen citizen, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
