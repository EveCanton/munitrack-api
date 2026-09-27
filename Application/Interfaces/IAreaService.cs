using Application.Dtos;

namespace Application.Interfaces;

public interface IAreaService
{
    Task<IReadOnlyList<AreaDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<AreaDto> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<AreaDto> CreateAsync(AreaRequest request, CancellationToken cancellationToken);
    Task<AreaDto> UpdateAsync(int id, AreaRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
