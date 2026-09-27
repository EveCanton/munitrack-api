using Application.Dtos;
using Domain.Entities;

namespace Application.Services;

internal static class MappingExtensions
{
    internal static AreaDto ToDto(this Area area) =>
        new(area.Id, area.Name, area.Description, !area.IsDeleted);

    internal static CitizenDto ToDto(this Citizen citizen) =>
        new(citizen.DNI, citizen.Name, citizen.LastName, citizen.Email, citizen.Phone,
            citizen.Address, citizen.MustChangePassword, !citizen.IsDeleted);

    internal static OperatorDto ToDto(this Operator operatorEntity) =>
        new(operatorEntity.NLegajo, operatorEntity.DNI, operatorEntity.Name,
            operatorEntity.LastName, operatorEntity.Phone, operatorEntity.Email,
            operatorEntity.Role, !operatorEntity.IsDeleted);

    internal static IncidenceDto ToDto(this Incidence incidence) =>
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
            incidence.Area.ToDto(),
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
