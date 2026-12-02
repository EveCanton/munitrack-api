using Application.Dtos;

namespace Application.Interfaces;

public interface IOperatorService
{
    Task<IReadOnlyList<OperatorDto>> GetAllAsync();
    Task<OperatorDto> GetByLegajoAsync(int legajo);
    Task<OperatorDto> CreateAsync(CreateOperatorRequest request);
    Task<OperatorDto> UpdateAsync(int legajo, UpdateOperatorRequest request);
    Task DeleteAsync(int legajo);
}
