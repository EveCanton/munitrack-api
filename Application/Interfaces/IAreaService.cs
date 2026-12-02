using Application.Dtos;

namespace Application.Interfaces;

public interface IAreaService
{
    Task<IReadOnlyList<AreaDto>> GetAllAsync();
    Task<AreaDto> GetByIdAsync(int id);
    Task<AreaDto> CreateAsync(AreaRequest request);
    Task<AreaDto> UpdateAsync(int id, AreaRequest request);
    Task DeleteAsync(int id);
}
