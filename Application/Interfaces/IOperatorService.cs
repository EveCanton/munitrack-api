using Application.Dtos;

namespace Application.Interfaces;

public interface IOperatorService
{
    Task<IReadOnlyList<OperatorDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<OperatorDto> GetByLegajoAsync(int legajo, CancellationToken cancellationToken);
    Task<OperatorDto> CreateAsync(CreateOperatorRequest request, CancellationToken cancellationToken);
    Task<OperatorDto> UpdateAsync(int legajo, UpdateOperatorRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int legajo, CancellationToken cancellationToken);
}
