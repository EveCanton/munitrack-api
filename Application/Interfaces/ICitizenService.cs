using Application.Dtos;

namespace Application.Interfaces;

public interface ICitizenService
{
    Task<IReadOnlyList<CitizenDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<CitizenDto> GetByDniAsync(int dni, CancellationToken cancellationToken);
    Task<CreateCitizenResponse> CreateAsync(CitizenRequest request, CancellationToken cancellationToken);
    Task<CitizenDto> UpdateAsync(int dni, UpdateCitizenRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int dni, CancellationToken cancellationToken);
    Task<ResetPasswordResponse> ResetPasswordAsync(int dni, CancellationToken cancellationToken);
}
