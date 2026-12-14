using Application.Common;
using Application.Dtos;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class AreaService : IAreaService
{
    private readonly IAreaRepository _repository;

    public AreaService(IAreaRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<AreaDto>> GetAllAsync()
    {
        return (await _repository.GetAllAsync()).Select(item => ToDto(item)).ToList();
    }

    public async Task<AreaDto> GetByIdAsync(int id)
    {
        return ToDto(await FindAsync(id));
    }

    public async Task<AreaDto> CreateAsync(AreaRequest request)
    {
        var name = request.Name.Trim();
        if (await _repository.ExistsByNameAsync(name, null))
        {
            throw new ConflictException("Ya existe un área con ese nombre.");
        }

        var area = new Area { Name = name, Description = CleanOptional(request.Description) };
        await _repository.AddAsync(area);
        await _repository.SaveChangesAsync();
        return ToDto(area);
    }

    public async Task<AreaDto> UpdateAsync(int id, AreaRequest request)
    {
        var area = await FindAsync(id);
        var name = request.Name.Trim();
        if (await _repository.ExistsByNameAsync(name, id))
        {
            throw new ConflictException("Ya existe un área con ese nombre.");
        }

        area.Name = name;
        area.Description = CleanOptional(request.Description);
        await _repository.SaveChangesAsync();
        return ToDto(area);
    }

    public async Task DeleteAsync(int id)
    {
        var area = await FindAsync(id);
        area.IsDeleted = true;
        await _repository.SaveChangesAsync();
    }

    private async Task<Area> FindAsync(int id)
    {
        return await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"No se encontró el área {id}.");
    }

    private static AreaDto ToDto(Area area)
    {
        return new AreaDto
        {
            Id = area.Id,
            Name = area.Name,
            Description = area.Description,
            IsActive = !area.IsDeleted
        };
    }

    private static string? CleanOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
