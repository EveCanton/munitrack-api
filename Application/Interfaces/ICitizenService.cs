using Application.Dtos;

namespace Application.Interfaces;

public interface ICitizenService
{
    Task<IReadOnlyList<CitizenDto>> GetAllAsync();
    Task<CitizenDto> GetByDniAsync(int dni);
    Task<CreateCitizenResponse> CreateAsync(CitizenRequest request);
    Task<CitizenDto> UpdateAsync(int dni, UpdateCitizenRequest request);
    Task DeleteAsync(int dni);
    Task<ResetPasswordResponse> ResetPasswordAsync(int dni);
}
