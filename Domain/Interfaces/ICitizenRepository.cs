using Domain.Entities;

namespace Domain.Interfaces;

public interface ICitizenRepository : IRepository<Citizen>
{
    Task<IReadOnlyList<Citizen>> GetAllAsync();
    Task<Citizen?> GetByDniAsync(int dni);
    Task<bool> ExistsByEmailAsync(string email, int? excludingDni);
}
