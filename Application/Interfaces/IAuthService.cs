using Application.Dtos;

namespace Application.Interfaces;

public interface IAuthService
{
    Task<AuthenticatedUserDto?> ValidateOperatorAsync(OperatorLoginRequest request);
    Task<AuthenticatedUserDto?> ValidateCitizenAsync(CitizenLoginRequest request);
    Task ChangeCitizenPasswordAsync(int citizenDni, ChangePasswordRequest request);
}
