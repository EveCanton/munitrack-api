using Application.Common;
using Application.Dtos;
using Application.Interfaces;
using Domain.Enum;
using Domain.Interfaces;

namespace Application.Services;

public class AuthService : IAuthService
{
    private readonly IOperatorRepository _operatorRepository;
    private readonly ICitizenRepository _citizenRepository;

    public AuthService(
        IOperatorRepository operatorRepository,
        ICitizenRepository citizenRepository)
    {
        _operatorRepository = operatorRepository;
        _citizenRepository = citizenRepository;
    }

    public async Task<AuthenticatedUserDto?> ValidateOperatorAsync(
        OperatorLoginRequest request)
    {
        var operatorEntity = await _operatorRepository.GetByLegajoAsync(request.NLegajo);
        if (operatorEntity is null || !BCrypt.Net.BCrypt.Verify(request.Password, operatorEntity.PasswordHash))
        {
            return null;
        }

        return new AuthenticatedUserDto
        {
            Id = operatorEntity.NLegajo.ToString(),
            Name = operatorEntity.Name,
            LastName = operatorEntity.LastName,
            Role = operatorEntity.Role
        };
    }

    public async Task<AuthenticatedUserDto?> ValidateCitizenAsync(
        CitizenLoginRequest request)
    {
        var citizen = await _citizenRepository.GetByDniAsync(request.Dni);
        if (citizen is null || !BCrypt.Net.BCrypt.Verify(request.Password, citizen.PasswordHash))
        {
            return null;
        }

        return new AuthenticatedUserDto
        {
            Id = citizen.DNI.ToString(),
            Name = citizen.Name,
            LastName = citizen.LastName,
            Role = Role.Citizen,
            MustChangePassword = citizen.MustChangePassword
        };
    }

    public async Task ChangeCitizenPasswordAsync(
        int citizenDni,
        ChangePasswordRequest request)
    {
        var citizen = await _citizenRepository.GetByDniAsync(citizenDni)
            ?? throw new NotFoundException("No se encontró el ciudadano autenticado.");

        if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, citizen.PasswordHash))
        {
            throw new ValidationException("La contraseña actual es incorrecta.");
        }

        if (BCrypt.Net.BCrypt.Verify(request.NewPassword, citizen.PasswordHash))
        {
            throw new ValidationException("La nueva contraseña debe ser diferente de la actual.");
        }

        citizen.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword, workFactor: 12);
        citizen.MustChangePassword = false;
        await _citizenRepository.SaveChangesAsync();
    }
}
