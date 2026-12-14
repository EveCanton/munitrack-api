using Application.Common;
using Application.Dtos;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enum;
using Domain.Interfaces;

namespace Application.Services;

public class OperatorService : IOperatorService
{
    private readonly IOperatorRepository _repository;
    public OperatorService(IOperatorRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<OperatorDto>> GetAllAsync()
    {
        return (await _repository.GetAllAsync())
            .Where(item => item.Role != Role.SysAdmin)
            .Select(item => ToDto(item))
            .ToList();
    }

    public async Task<OperatorDto> GetByLegajoAsync(int legajo)
    {
        return ToDto(await FindManageableAsync(legajo));
    }

    public async Task<OperatorDto> CreateAsync(
        CreateOperatorRequest request)
    {
        ValidateManageableRole(request.Role);
        if (await _repository.GetByLegajoAsync(request.NLegajo) is not null)
        {
            throw new ConflictException($"Ya existe un operador con legajo {request.NLegajo}.");
        }

        await ValidateUniqueDataAsync(request.Dni, request.Email, null);
        var operatorEntity = new Operator
        {
            NLegajo = request.NLegajo,
            DNI = request.Dni,
            Name = request.Name.Trim(),
            LastName = request.LastName.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password, workFactor: 12),
            Phone = request.Phone.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            Role = request.Role
        };

        await _repository.AddAsync(operatorEntity);
        await _repository.SaveChangesAsync();
        return ToDto(operatorEntity);
    }

    public async Task<OperatorDto> UpdateAsync(
        int legajo,
        UpdateOperatorRequest request)
    {
        var operatorEntity = await FindManageableAsync(legajo);
        ValidateManageableRole(request.Role);
        await ValidateUniqueDataAsync(request.Dni, request.Email, legajo);

        operatorEntity.DNI = request.Dni;
        operatorEntity.Name = request.Name.Trim();
        operatorEntity.LastName = request.LastName.Trim();
        operatorEntity.Phone = request.Phone.Trim();
        operatorEntity.Email = request.Email.Trim().ToLowerInvariant();
        operatorEntity.Role = request.Role;
        if (!string.IsNullOrWhiteSpace(request.Password))
        {
            operatorEntity.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password, workFactor: 12);
        }

        await _repository.SaveChangesAsync();
        return ToDto(operatorEntity);
    }

    public async Task DeleteAsync(int legajo)
    {
        var operatorEntity = await FindManageableAsync(legajo);
        operatorEntity.IsDeleted = true;
        await _repository.SaveChangesAsync();
    }

    private async Task<Operator> FindManageableAsync(int legajo)
    {
        var operatorEntity = await _repository.GetByLegajoAsync(legajo)
            ?? throw new NotFoundException($"No se encontró el operador con legajo {legajo}.");
        if (operatorEntity.Role == Role.SysAdmin)
        {
            throw new ForbiddenException("La cuenta SysAdmin está protegida.");
        }

        return operatorEntity;
    }

    private async Task ValidateUniqueDataAsync(
        int dni,
        string email,
        int? excludingLegajo)
    {
        if (await _repository.ExistsByDniAsync(dni, excludingLegajo))
        {
            throw new ConflictException($"Ya existe un operador con DNI {dni}.");
        }

        if (await _repository.ExistsByEmailAsync(email.Trim(), excludingLegajo))
        {
            throw new ConflictException("Ya existe un operador con ese email.");
        }
    }

    private static void ValidateManageableRole(Role role)
    {
        if (role is not Role.OperatorElite and not Role.OperatorBasic)
        {
            throw new ValidationException("Solo pueden administrarse operadores Elite o Basic.");
        }
    }

    private static OperatorDto ToDto(Operator operatorEntity)
    {
        return new OperatorDto
        {
            NLegajo = operatorEntity.NLegajo,
            Dni = operatorEntity.DNI,
            Name = operatorEntity.Name,
            LastName = operatorEntity.LastName,
            Phone = operatorEntity.Phone,
            Email = operatorEntity.Email,
            Role = operatorEntity.Role,
            IsActive = !operatorEntity.IsDeleted
        };
    }
}
