using Application.Common;
using Application.Dtos;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public sealed class AreaService(IAreaRepository repository) : IAreaService
{
    public async Task<IReadOnlyList<AreaDto>> GetAllAsync() =>
        (await repository.GetAllAsync()).Select(item => ToDto(item)).ToList();

    public async Task<AreaDto> GetByIdAsync(int id) =>
        ToDto(await FindAsync(id));

    public async Task<AreaDto> CreateAsync(AreaRequest request)
    {
        var name = request.Name.Trim();
        if (await repository.ExistsByNameAsync(name, null))
        {
            throw new ConflictException("Ya existe un área con ese nombre.");
        }

        var area = new Area { Name = name, Description = CleanOptional(request.Description) };
        await repository.AddAsync(area);
        await repository.SaveChangesAsync();
        return ToDto(area);
    }

    public async Task<AreaDto> UpdateAsync(int id, AreaRequest request)
    {
        var area = await FindAsync(id);
        var name = request.Name.Trim();
        if (await repository.ExistsByNameAsync(name, id))
        {
            throw new ConflictException("Ya existe un área con ese nombre.");
        }

        area.Name = name;
        area.Description = CleanOptional(request.Description);
        await repository.SaveChangesAsync();
        return ToDto(area);
    }

    public async Task DeleteAsync(int id)
    {
        var area = await FindAsync(id);
        area.IsDeleted = true;
        await repository.SaveChangesAsync();
    }

    private async Task<Area> FindAsync(int id) =>
        await repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"No se encontró el área {id}.");

    private static AreaDto ToDto(Area area) =>
        new(area.Id, area.Name, area.Description, !area.IsDeleted);

    private static string? CleanOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
