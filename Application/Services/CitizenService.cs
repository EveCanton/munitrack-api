using System.Security.Cryptography;
using Application.Common;
using Application.Dtos;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class CitizenService : ICitizenService
{
    private readonly ICitizenRepository _repository;
    private const string AllowedPasswordCharacters =
        "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789!@$?";

    public CitizenService(ICitizenRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<CitizenDto>> GetAllAsync()
    {
        return (await _repository.GetAllAsync()).Select(item => ToDto(item)).ToList();
    }

    public async Task<CitizenDto> GetByDniAsync(int dni)
    {
        return ToDto(await FindAsync(dni));
    }

    public async Task<CreateCitizenResponse> CreateAsync(
        CitizenRequest request)
    {
        if (await _repository.GetByDniAsync(request.Dni) is not null)
        {
            throw new ConflictException($"Ya existe un ciudadano con DNI {request.Dni}.");
        }

        var email = request.Email.Trim().ToLowerInvariant();
        if (await _repository.ExistsByEmailAsync(email, null))
        {
            throw new ConflictException("Ya existe un ciudadano con ese email.");
        }

        var temporaryPassword = GenerateTemporaryPassword();
        var citizen = new Citizen
        {
            DNI = request.Dni,
            Name = request.Name.Trim(),
            LastName = request.LastName.Trim(),
            Email = email,
            Phone = request.Phone.Trim(),
            Address = request.Address.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(temporaryPassword, workFactor: 12),
            MustChangePassword = true
        };

        await _repository.AddAsync(citizen);
        await _repository.SaveChangesAsync();
        return new CreateCitizenResponse
        {
            Citizen = ToDto(citizen),
            TemporaryPassword = temporaryPassword
        };
    }

    public async Task<CitizenDto> UpdateAsync(
        int dni,
        UpdateCitizenRequest request)
    {
        var citizen = await FindAsync(dni);
        if (request.Dni != dni)
        {
            throw new ValidationException("El DNI no se puede modificar.");
        }

        var email = request.Email.Trim().ToLowerInvariant();
        if (await _repository.ExistsByEmailAsync(email, dni))
        {
            throw new ConflictException("Ya existe un ciudadano con ese email.");
        }

        citizen.Name = request.Name.Trim();
        citizen.LastName = request.LastName.Trim();
        citizen.Email = email;
        citizen.Phone = request.Phone.Trim();
        citizen.Address = request.Address.Trim();
        await _repository.SaveChangesAsync();
        return ToDto(citizen);
    }

    public async Task DeleteAsync(int dni)
    {
        var citizen = await FindAsync(dni);
        citizen.IsDeleted = true;
        await _repository.SaveChangesAsync();
    }

    public async Task<ResetPasswordResponse> ResetPasswordAsync(int dni)
    {
        var citizen = await FindAsync(dni);
        var temporaryPassword = GenerateTemporaryPassword();
        citizen.PasswordHash = BCrypt.Net.BCrypt.HashPassword(temporaryPassword, workFactor: 12);
        citizen.MustChangePassword = true;
        await _repository.SaveChangesAsync();
        return new ResetPasswordResponse { TemporaryPassword = temporaryPassword };
    }

    private async Task<Citizen> FindAsync(int dni)
    {
        return await _repository.GetByDniAsync(dni)
            ?? throw new NotFoundException($"No se encontró el ciudadano con DNI {dni}.");
    }

    private static string GenerateTemporaryPassword()
    {
        var password = new char[12];
        for (var index = 0; index < password.Length; index++)
        {
            password[index] = AllowedPasswordCharacters[RandomNumberGenerator.GetInt32(AllowedPasswordCharacters.Length)];
        }

        return new string(password);
    }

    private static CitizenDto ToDto(Citizen citizen)
    {
        return new CitizenDto
        {
            Dni = citizen.DNI,
            Name = citizen.Name,
            LastName = citizen.LastName,
            Email = citizen.Email,
            Phone = citizen.Phone,
            Address = citizen.Address,
            MustChangePassword = citizen.MustChangePassword,
            IsActive = !citizen.IsDeleted
        };
    }
}
