using Application.Common;
using Application.Dtos;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public sealed class AreaService(IAreaRepository repository) : IAreaService
{
    public async Task<IReadOnlyList<AreaDto>> GetAllAsync(CancellationToken cancellationToken) =>
        (await repository.GetAllAsync(cancellationToken)).Select(item => item.ToDto()).ToList();

    public async Task<AreaDto> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        (await FindAsync(id, cancellationToken)).ToDto();

    public async Task<AreaDto> CreateAsync(AreaRequest request, CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();
        if (await repository.ExistsByNameAsync(name, null, cancellationToken))
        {
            throw new ConflictException("Ya existe un área con ese nombre.");
        }

        var area = new Area { Name = name, Description = CleanOptional(request.Description) };
        await repository.AddAsync(area, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return area.ToDto();
    }

    public async Task<AreaDto> UpdateAsync(int id, AreaRequest request, CancellationToken cancellationToken)
    {
        var area = await FindAsync(id, cancellationToken);
        var name = request.Name.Trim();
        if (await repository.ExistsByNameAsync(name, id, cancellationToken))
        {
            throw new ConflictException("Ya existe un área con ese nombre.");
        }

        area.Name = name;
        area.Description = CleanOptional(request.Description);
        await repository.SaveChangesAsync(cancellationToken);
        return area.ToDto();
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var area = await FindAsync(id, cancellationToken);
        area.IsDeleted = true;
        await repository.SaveChangesAsync(cancellationToken);
    }

    private async Task<Area> FindAsync(int id, CancellationToken cancellationToken) =>
        await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"No se encontró el área {id}.");

    private static string? CleanOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
