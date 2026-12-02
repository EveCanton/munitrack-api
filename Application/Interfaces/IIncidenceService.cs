using Application.Dtos;

namespace Application.Interfaces;

public interface IIncidenceService
{
    Task<IReadOnlyList<IncidenceDto>> GetAllAsync();
    Task<IncidenceDto> GetByIdAsync(int id);
    Task<IncidenceDto> CreateAsync(CreateIncidenceRequest request);
    Task<IncidenceDto> UpdateAsync(int id, UpdateIncidenceRequest request);
    Task DeleteAsync(int id);
    Task<IReadOnlyList<IncidenceDto>> GetForCitizenAsync(int citizenDni);
    Task<IncidenceDto> GetForCitizenByIdAsync(int citizenDni, int id);
}
