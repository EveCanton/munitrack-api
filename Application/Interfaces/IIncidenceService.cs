using Application.Dtos;

namespace Application.Interfaces;

public interface IIncidenceService
{
    Task<IReadOnlyList<IncidenceDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<IncidenceDto> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<IncidenceDto> CreateAsync(CreateIncidenceRequest request, CancellationToken cancellationToken);
    Task<IncidenceDto> UpdateAsync(int id, UpdateIncidenceRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
    Task<IReadOnlyList<IncidenceDto>> GetForCitizenAsync(int citizenDni, CancellationToken cancellationToken);
    Task<IncidenceDto> GetForCitizenByIdAsync(int citizenDni, int id, CancellationToken cancellationToken);
}
