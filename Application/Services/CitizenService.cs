using Application.Common;
using Application.Dtos;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public sealed class CitizenService(
    ICitizenRepository repository,
    IPasswordHasher passwordHasher,
    ITemporaryPasswordGenerator passwordGenerator) : ICitizenService
{
    public async Task<IReadOnlyList<CitizenDto>> GetAllAsync() =>
        (await repository.GetAllAsync()).Select(item => ToDto(item)).ToList();

    public async Task<CitizenDto> GetByDniAsync(int dni) =>
        ToDto(await FindAsync(dni));

    public async Task<CreateCitizenResponse> CreateAsync(
        CitizenRequest request)
    {
        if (await repository.GetByDniAsync(request.Dni) is not null)
        {
            throw new ConflictException($"Ya existe un ciudadano con DNI {request.Dni}.");
        }

        var email = request.Email.Trim().ToLowerInvariant();
        if (await repository.ExistsByEmailAsync(email, null))
        {
            throw new ConflictException("Ya existe un ciudadano con ese email.");
        }

        var temporaryPassword = passwordGenerator.Generate();
        var citizen = new Citizen
        {
            DNI = request.Dni,
            Name = request.Name.Trim(),
            LastName = request.LastName.Trim(),
            Email = email,
            Phone = request.Phone.Trim(),
            Address = request.Address.Trim(),
            PasswordHash = passwordHasher.Hash(temporaryPassword),
            MustChangePassword = true
        };

        await repository.AddAsync(citizen);
        await repository.SaveChangesAsync();
        return new CreateCitizenResponse(ToDto(citizen), temporaryPassword);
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
        if (await repository.ExistsByEmailAsync(email, dni))
        {
            throw new ConflictException("Ya existe un ciudadano con ese email.");
        }

        citizen.Name = request.Name.Trim();
        citizen.LastName = request.LastName.Trim();
        citizen.Email = email;
        citizen.Phone = request.Phone.Trim();
        citizen.Address = request.Address.Trim();
        await repository.SaveChangesAsync();
        return ToDto(citizen);
    }

    public async Task DeleteAsync(int dni)
    {
        var citizen = await FindAsync(dni);
        citizen.IsDeleted = true;
        await repository.SaveChangesAsync();
    }

    public async Task<ResetPasswordResponse> ResetPasswordAsync(int dni)
    {
        var citizen = await FindAsync(dni);
        var temporaryPassword = passwordGenerator.Generate();
        citizen.PasswordHash = passwordHasher.Hash(temporaryPassword);
        citizen.MustChangePassword = true;
        await repository.SaveChangesAsync();
        return new ResetPasswordResponse(temporaryPassword);
    }

    private async Task<Citizen> FindAsync(int dni) =>
        await repository.GetByDniAsync(dni)
            ?? throw new NotFoundException($"No se encontró el ciudadano con DNI {dni}.");

    private static CitizenDto ToDto(Citizen citizen) =>
        new(citizen.DNI, citizen.Name, citizen.LastName, citizen.Email, citizen.Phone,
            citizen.Address, citizen.MustChangePassword, !citizen.IsDeleted);
}
