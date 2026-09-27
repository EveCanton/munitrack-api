using Application.Dtos;

namespace Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> LoginOperatorAsync(OperatorLoginRequest request, CancellationToken cancellationToken);
    Task<AuthResponse> LoginCitizenAsync(CitizenLoginRequest request, CancellationToken cancellationToken);
    Task ChangeCitizenPasswordAsync(int citizenDni, ChangePasswordRequest request, CancellationToken cancellationToken);
}

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string passwordHash);
}

public interface ITokenService
{
    TokenResult Create(string id, string name, string lastName, string role);
}

public interface ITemporaryPasswordGenerator
{
    string Generate();
}
