using Application.Common;
using Application.Dtos;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class IncidenceService : IIncidenceService
{
    private readonly IIncidenceRepository _incidenceRepository;
    private readonly ICitizenRepository _citizenRepository;
    private readonly IOperatorRepository _operatorRepository;
    private readonly IAreaRepository _areaRepository;
    private readonly IGeographyService _geographyService;

    public IncidenceService(
        IIncidenceRepository incidenceRepository,
        ICitizenRepository citizenRepository,
        IOperatorRepository operatorRepository,
        IAreaRepository areaRepository,
        IGeographyService geographyService)
    {
        _incidenceRepository = incidenceRepository;
        _citizenRepository = citizenRepository;
        _operatorRepository = operatorRepository;
        _areaRepository = areaRepository;
        _geographyService = geographyService;
    }

    public async Task<IReadOnlyList<IncidenceDto>> GetAllAsync()
    {
        return (await _incidenceRepository.GetAllAsync()).Select(item => ToDto(item)).ToList();
    }

    public async Task<IncidenceDto> GetByIdAsync(int id)
    {
        return ToDto(await FindAsync(id));
    }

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
        await _incidenceRepository.AddAsync(incidence);
        await _incidenceRepository.SaveChangesAsync();
        return ToDto(incidence);
    }

    public async Task<IncidenceDto> UpdateAsync(
        int id,
        UpdateIncidenceRequest request)
    {
        ValidateDate(request.Date);
        var incidence = await FindAsync(id);
        var (citizen, operatorEntity, area) = await FindRelationsAsync(request);

        if (!incidence.LocationVerified ||
            !string.Equals(incidence.Address, request.Address.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            await SetLocationAsync(incidence, request);
        }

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
        await _incidenceRepository.SaveChangesAsync();
        return ToDto(incidence);
    }

    public async Task DeleteAsync(int id)
    {
        var incidence = await FindAsync(id);
        incidence.IsDeleted = true;
        await _incidenceRepository.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<IncidenceDto>> GetForCitizenAsync(int citizenDni)
    {
        return (await _incidenceRepository.GetByCitizenDniAsync(citizenDni))
            .Select(item => ToDto(item))
            .ToList();
    }

    public async Task<IncidenceDto> GetForCitizenByIdAsync(
        int citizenDni,
        int id)
    {
        var incidence = await _incidenceRepository.GetByIdAndCitizenDniAsync(id, citizenDni)
            ?? throw new NotFoundException($"No se encontró la incidencia {id}.");
        return ToDto(incidence);
    }

    private async Task<Incidence> FindAsync(int id)
    {
        return await _incidenceRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"No se encontró la incidencia {id}.");
    }

    private async Task<(Citizen Citizen, Operator Operator, Area Area)> FindRelationsAsync(
        IncidenceRequest request)
    {
        var citizen = await _citizenRepository.GetByDniAsync(request.CitizenDni)
            ?? throw new NotFoundException($"No se encontró el ciudadano con DNI {request.CitizenDni}.");
        var operatorEntity = await _operatorRepository.GetByLegajoAsync(request.OperatorNLegajo)
            ?? throw new NotFoundException($"No se encontró el operador con legajo {request.OperatorNLegajo}.");
        var area = await _areaRepository.GetByIdAsync(request.AreaId)
            ?? throw new NotFoundException($"No se encontró el área {request.AreaId}.");
        return (citizen, operatorEntity, area);
    }

    private async Task SetLocationAsync(
        Incidence incidence,
        IncidenceRequest request)
    {
        NormalizedAddressDto normalized;
        try
        {
            normalized = await _geographyService.NormalizeAddressAsync(request.Address);
        }
        catch (NotFoundException)
        {
            throw new ValidationException("No se encontró la dirección en Georef. Revisala e intentá nuevamente.");
        }

        incidence.Address = request.Address.Trim();
        incidence.NormalizedAddress = normalized.NormalizedAddress;
        incidence.Province = normalized.Province;
        incidence.Municipality = normalized.Municipality;
        incidence.Locality = normalized.Locality;
        incidence.Latitude = normalized.Latitude;
        incidence.Longitude = normalized.Longitude;
        incidence.LocationVerified = true;
    }

    private static void ValidateDate(DateTime date)
    {
        if (date.Date > DateTime.UtcNow.Date)
        {
            throw new ValidationException("La fecha de la incidencia no puede ser futura.");
        }
    }

    private static DateTime ToUtc(DateTime date)
    {
        return date.Kind switch
        {
            DateTimeKind.Utc => date,
            DateTimeKind.Local => date.ToUniversalTime(),
            _ => DateTime.SpecifyKind(date, DateTimeKind.Utc)
        };
    }

    private static IncidenceDto ToDto(Incidence incidence)
    {
        return new IncidenceDto
        {
            Id = incidence.Id,
            Date = incidence.Date,
            Type = incidence.Type,
            Description = incidence.Description,
            State = incidence.State,
            CitizenDni = incidence.CitizenDni,
            OperatorNLegajo = incidence.OperatorNLegajo,
            AreaId = incidence.AreaId,
            Citizen = new CitizenSummaryDto
            {
                Dni = incidence.CitizenDni,
                Name = incidence.Citizen.Name,
                LastName = incidence.Citizen.LastName
            },
            Operator = new OperatorSummaryDto
            {
                NLegajo = incidence.OperatorNLegajo,
                Name = incidence.Operator.Name,
                LastName = incidence.Operator.LastName
            },
            Area = new AreaDto
            {
                Id = incidence.Area.Id,
                Name = incidence.Area.Name,
                Description = incidence.Area.Description,
                IsActive = !incidence.Area.IsDeleted
            },
            Address = incidence.Address,
            NormalizedAddress = incidence.NormalizedAddress,
            Province = incidence.Province,
            Municipality = incidence.Municipality,
            Locality = incidence.Locality,
            Latitude = incidence.Latitude,
            Longitude = incidence.Longitude,
            LocationVerified = incidence.LocationVerified,
            IsActive = !incidence.IsDeleted
        };
    }
}
