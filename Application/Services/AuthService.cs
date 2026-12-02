using Application.Common;
using Application.Dtos;
using Application.Interfaces;
using Domain.Enum;
using Domain.Interfaces;

namespace Application.Services;

public sealed class AuthService(
    IOperatorRepository operatorRepository,
    ICitizenRepository citizenRepository,
    IPasswordHasher passwordHasher) : IAuthService
{
    public async Task<AuthenticatedAccount?> ValidateOperatorAsync(
        OperatorLoginRequest request)
    {
        var operatorEntity = await operatorRepository.GetByLegajoAsync(request.NLegajo);
        if (operatorEntity is null || !passwordHasher.Verify(request.Password, operatorEntity.PasswordHash))
        {
            return null;
        }

        return new AuthenticatedAccount(
            operatorEntity.NLegajo.ToString(),
            operatorEntity.Name,
            operatorEntity.LastName,
            operatorEntity.Role,
            false);
    }

    public async Task<AuthenticatedAccount?> ValidateCitizenAsync(
        CitizenLoginRequest request)
    {
        var citizen = await citizenRepository.GetByDniAsync(request.Dni);
        if (citizen is null || !passwordHasher.Verify(request.Password, citizen.PasswordHash))
        {
            return null;
        }

        return new AuthenticatedAccount(
            citizen.DNI.ToString(),
            citizen.Name,
            citizen.LastName,
            Role.Citizen,
            citizen.MustChangePassword);
    }

    public async Task ChangeCitizenPasswordAsync(
        int citizenDni,
        ChangePasswordRequest request)
    {
        var citizen = await citizenRepository.GetByDniAsync(citizenDni)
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
        await citizenRepository.SaveChangesAsync();
    }
}
