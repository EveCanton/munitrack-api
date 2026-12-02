using Application.Dtos;

namespace Application.Interfaces;

public interface IAuthService
{
    Task<AuthenticatedAccount?> ValidateOperatorAsync(OperatorLoginRequest request);
    Task<AuthenticatedAccount?> ValidateCitizenAsync(CitizenLoginRequest request);
    Task ChangeCitizenPasswordAsync(int citizenDni, ChangePasswordRequest request);
}

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string passwordHash);
}

public interface ITemporaryPasswordGenerator
{
    string Generate();
}
