using Application.Common;
using Application.Dtos;
using Application.Interfaces;
using Domain.Enum;
using Domain.Interfaces;

namespace Application.Services;

public sealed class AuthService(
    IOperatorRepository operatorRepository,
    ICitizenRepository citizenRepository,
    IPasswordHasher passwordHasher,
    ITokenService tokenService) : IAuthService
{
    public async Task<AuthResponse> LoginOperatorAsync(
        OperatorLoginRequest request,
        CancellationToken cancellationToken)
    {
        var operatorEntity = await operatorRepository.GetByLegajoAsync(request.NLegajo, cancellationToken);
        if (operatorEntity is null || !passwordHasher.Verify(request.Password, operatorEntity.PasswordHash))
        {
            throw new UnauthorizedException("El legajo o la contraseña son incorrectos.");
        }

        var token = tokenService.Create(
            operatorEntity.NLegajo.ToString(),
            operatorEntity.Name,
            operatorEntity.LastName,
            operatorEntity.Role.ToString());

        return new AuthResponse(
            token.AccessToken,
            token.ExpiresAt,
            false,
            new AuthUserDto(
                operatorEntity.NLegajo.ToString(),
                $"{operatorEntity.Name} {operatorEntity.LastName}",
                operatorEntity.Role));
    }

    public async Task<AuthResponse> LoginCitizenAsync(
        CitizenLoginRequest request,
        CancellationToken cancellationToken)
    {
        var citizen = await citizenRepository.GetByDniAsync(request.Dni, cancellationToken);
        if (citizen is null || !passwordHasher.Verify(request.Password, citizen.PasswordHash))
        {
            throw new UnauthorizedException("El DNI o la contraseña son incorrectos.");
        }

        var token = tokenService.Create(
            citizen.DNI.ToString(),
            citizen.Name,
            citizen.LastName,
            Role.Citizen.ToString());

        return new AuthResponse(
            token.AccessToken,
            token.ExpiresAt,
            citizen.MustChangePassword,
            new AuthUserDto(
                citizen.DNI.ToString(),
                $"{citizen.Name} {citizen.LastName}",
                Role.Citizen));
    }

    public async Task ChangeCitizenPasswordAsync(
        int citizenDni,
        ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        var citizen = await citizenRepository.GetByDniAsync(citizenDni, cancellationToken)
            ?? throw new NotFoundException("No se encontró el ciudadano autenticado.");

        if (!passwordHasher.Verify(request.CurrentPassword, citizen.PasswordHash))
        {
            throw new ValidationException("La contraseña actual es incorrecta.");
        }

        if (passwordHasher.Verify(request.NewPassword, citizen.PasswordHash))
        {
            throw new ValidationException("La nueva contraseña debe ser diferente de la actual.");
        }

        citizen.PasswordHash = passwordHasher.Hash(request.NewPassword);
        citizen.MustChangePassword = false;
        await citizenRepository.SaveChangesAsync(cancellationToken);
    }
}
