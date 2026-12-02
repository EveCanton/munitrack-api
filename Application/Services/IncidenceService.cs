using Application.Common;
using Application.Dtos;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public sealed class IncidenceService(
    IIncidenceRepository incidenceRepository,
    ICitizenRepository citizenRepository,
    IOperatorRepository operatorRepository,
    IAreaRepository areaRepository,
    IGeographyService geographyService) : IIncidenceService
{
    public async Task<IReadOnlyList<IncidenceDto>> GetAllAsync() =>
        (await incidenceRepository.GetAllAsync()).Select(item => ToDto(item)).ToList();

    public async Task<IncidenceDto> GetByIdAsync(int id) =>
        ToDto(await FindAsync(id));

    public async Task<IncidenceDto> CreateAsync(
        CreateIncidenceRequest request)
    {
        ValidateDate(request.Date);
        var (citizen, operatorEntity, area) = await FindRelationsAsync(request);
        var incidence = new Incidence
        {
            Date = ToUtc(request.Date),
            Type = request.Type,
            Description = request.Description.Trim(),
            State = request.State,
            CitizenDni = citizen.DNI,
            Citizen = citizen,
            OperatorNLegajo = operatorEntity.NLegajo,
            Operator = operatorEntity,
            AreaId = area.Id,
            Area = area
        };

        await SetLocationAsync(incidence, request);
        await incidenceRepository.AddAsync(incidence);
        await incidenceRepository.SaveChangesAsync();
        return ToDto(incidence);
    }

    public async Task<IncidenceDto> UpdateAsync(
        int id,
        UpdateIncidenceRequest request)
    {
        ValidateDate(request.Date);
        var incidence = await FindAsync(id);
        var (citizen, operatorEntity, area) = await FindRelationsAsync(request);

        incidence.Date = ToUtc(request.Date);
        incidence.Type = request.Type;
        incidence.Description = request.Description.Trim();
        incidence.State = request.State;
        incidence.CitizenDni = citizen.DNI;
        incidence.Citizen = citizen;
        incidence.OperatorNLegajo = operatorEntity.NLegajo;
        incidence.Operator = operatorEntity;
        incidence.AreaId = area.Id;
        incidence.Area = area;
        await SetLocationAsync(incidence, request);
        await incidenceRepository.SaveChangesAsync();
        return ToDto(incidence);
    }

    public async Task DeleteAsync(int id)
    {
        var incidence = await FindAsync(id);
        incidence.IsDeleted = true;
        await incidenceRepository.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<IncidenceDto>> GetForCitizenAsync(
        int citizenDni) =>
        (await incidenceRepository.GetByCitizenDniAsync(citizenDni))
            .Select(item => ToDto(item))
            .ToList();

    public async Task<IncidenceDto> GetForCitizenByIdAsync(
        int citizenDni,
        int id)
    {
        var incidence = await incidenceRepository.GetByIdAndCitizenDniAsync(id, citizenDni)
            ?? throw new NotFoundException($"No se encontró la incidencia {id}.");
        return ToDto(incidence);
    }

    private async Task<Incidence> FindAsync(int id) =>
        await incidenceRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"No se encontró la incidencia {id}.");

    private async Task<(Citizen Citizen, Operator Operator, Area Area)> FindRelationsAsync(
        IncidenceRequest request)
    {
        var citizen = await citizenRepository.GetByDniAsync(request.CitizenDni)
            ?? throw new NotFoundException($"No se encontró el ciudadano con DNI {request.CitizenDni}.");
        var operatorEntity = await operatorRepository.GetByLegajoAsync(request.OperatorNLegajo)
            ?? throw new NotFoundException($"No se encontró el operador con legajo {request.OperatorNLegajo}.");
        var area = await areaRepository.GetByIdAsync(request.AreaId)
            ?? throw new NotFoundException($"No se encontró el área {request.AreaId}.");
        return (citizen, operatorEntity, area);
    }

    private async Task SetLocationAsync(
        Incidence incidence,
        IncidenceRequest request)
    {
        incidence.Address = request.Address.Trim();
        try
        {
            var normalized = await geographyService.NormalizeAddressAsync(request.Address);
            incidence.NormalizedAddress = normalized.NormalizedAddress;
            incidence.Province = normalized.Province;
            incidence.Municipality = normalized.Municipality;
            incidence.Locality = normalized.Locality;
            incidence.Latitude = normalized.Latitude;
            incidence.Longitude = normalized.Longitude;
            incidence.LocationVerified = true;
        }
        catch (NotFoundException)
        {
            SetManualLocation(incidence, request);
        }
        catch (ExternalServiceException)
        {
            SetManualLocation(incidence, request);
        }
    }

    private static void SetManualLocation(Incidence incidence, IncidenceRequest request)
    {
        incidence.NormalizedAddress = null;
        incidence.Province = string.IsNullOrWhiteSpace(request.Province) ? "Santa Fe" : request.Province.Trim();
        incidence.Municipality = string.IsNullOrWhiteSpace(request.Municipality)
            ? "Granadero Baigorria"
            : request.Municipality.Trim();
        incidence.Locality = string.IsNullOrWhiteSpace(request.Locality)
            ? "Granadero Baigorria"
            : request.Locality.Trim();
        incidence.Latitude = null;
        incidence.Longitude = null;
        incidence.LocationVerified = false;
    }

    private static void ValidateDate(DateTime date)
    {
        if (date.Date > DateTime.UtcNow.Date)
        {
            throw new ValidationException("La fecha de la incidencia no puede ser futura.");
        }
    }

    private static DateTime ToUtc(DateTime date) => date.Kind switch
    {
        DateTimeKind.Utc => date,
        DateTimeKind.Local => date.ToUniversalTime(),
        _ => DateTime.SpecifyKind(date, DateTimeKind.Utc)
    };

    private static IncidenceDto ToDto(Incidence incidence) =>
        new(
            incidence.Id,
            incidence.Date,
            incidence.Type,
            incidence.Description,
            incidence.State,
            incidence.CitizenDni,
            incidence.OperatorNLegajo,
            incidence.AreaId,
            new CitizenSummaryDto(incidence.CitizenDni, incidence.Citizen.Name, incidence.Citizen.LastName),
            new OperatorSummaryDto(incidence.OperatorNLegajo, incidence.Operator.Name, incidence.Operator.LastName),
            new AreaDto(incidence.Area.Id, incidence.Area.Name, incidence.Area.Description, !incidence.Area.IsDeleted),
            incidence.Address,
            incidence.NormalizedAddress,
            incidence.Province,
            incidence.Municipality,
            incidence.Locality,
            incidence.Latitude,
            incidence.Longitude,
            incidence.LocationVerified,
            !incidence.IsDeleted);
}
