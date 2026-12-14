using Application.Dtos;

namespace Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse?> LoginOperatorAsync(OperatorLoginRequest request);
    Task<AuthResponse?> LoginCitizenAsync(CitizenLoginRequest request);
    Task ChangeCitizenPasswordAsync(int citizenDni, ChangePasswordRequest request);
}
