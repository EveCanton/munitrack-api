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
    public async Task<IReadOnlyList<CitizenDto>> GetAllAsync(CancellationToken cancellationToken) =>
        (await repository.GetAllAsync(cancellationToken)).Select(item => item.ToDto()).ToList();

    public async Task<CitizenDto> GetByDniAsync(int dni, CancellationToken cancellationToken) =>
        (await FindAsync(dni, cancellationToken)).ToDto();

    public async Task<CreateCitizenResponse> CreateAsync(
        CitizenRequest request,
        CancellationToken cancellationToken)
    {
        if (await repository.GetByDniAsync(request.Dni, cancellationToken) is not null)
        {
            throw new ConflictException($"Ya existe un ciudadano con DNI {request.Dni}.");
        }

        var email = request.Email.Trim().ToLowerInvariant();
        if (await repository.ExistsByEmailAsync(email, null, cancellationToken))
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

        await repository.AddAsync(citizen, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return new CreateCitizenResponse(citizen.ToDto(), temporaryPassword);
    }

    public async Task<CitizenDto> UpdateAsync(
        int dni,
        UpdateCitizenRequest request,
        CancellationToken cancellationToken)
    {
        var citizen = await FindAsync(dni, cancellationToken);
        if (request.Dni != dni)
        {
            throw new ValidationException("El DNI no se puede modificar.");
        }

        var email = request.Email.Trim().ToLowerInvariant();
        if (await repository.ExistsByEmailAsync(email, dni, cancellationToken))
        {
            throw new ConflictException("Ya existe un ciudadano con ese email.");
        }

        citizen.Name = request.Name.Trim();
        citizen.LastName = request.LastName.Trim();
        citizen.Email = email;
        citizen.Phone = request.Phone.Trim();
        citizen.Address = request.Address.Trim();
        await repository.SaveChangesAsync(cancellationToken);
        return citizen.ToDto();
    }

    public async Task DeleteAsync(int dni, CancellationToken cancellationToken)
    {
        var citizen = await FindAsync(dni, cancellationToken);
        citizen.IsDeleted = true;
        await repository.SaveChangesAsync(cancellationToken);
    }

    public async Task<ResetPasswordResponse> ResetPasswordAsync(int dni, CancellationToken cancellationToken)
    {
        var citizen = await FindAsync(dni, cancellationToken);
        var temporaryPassword = passwordGenerator.Generate();
        citizen.PasswordHash = passwordHasher.Hash(temporaryPassword);
        citizen.MustChangePassword = true;
        await repository.SaveChangesAsync(cancellationToken);
        return new ResetPasswordResponse(temporaryPassword);
    }

    private async Task<Citizen> FindAsync(int dni, CancellationToken cancellationToken) =>
        await repository.GetByDniAsync(dni, cancellationToken)
            ?? throw new NotFoundException($"No se encontró el ciudadano con DNI {dni}.");
}
