using System.ComponentModel.DataAnnotations;
using Domain.Enum;

namespace Application.Dtos;

public class IncidenceRequest
{
    [Range(1_000_000, 99_999_999)]
    public int CitizenDni { get; set; }

    [Range(1, int.MaxValue)]
    public int OperatorNLegajo { get; set; }

    [Range(1, int.MaxValue)]
    public int AreaId { get; set; }

    [Required]
    public IncidenceType Type { get; set; }

    [Required]
    public IncidenceState State { get; set; } = IncidenceState.Started;

    public DateTime Date { get; set; } = DateTime.UtcNow;

    [Required, StringLength(1000, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;

    [Required, StringLength(300)]
    public string Address { get; set; } = string.Empty;

    [StringLength(300)]
    public string? NormalizedAddress { get; set; }

    [StringLength(100)]
    public string Province { get; set; } = "Santa Fe";

    [StringLength(100)]
    public string Municipality { get; set; } = "Granadero Baigorria";

    [StringLength(100)]
    public string Locality { get; set; } = "Granadero Baigorria";

    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public bool LocationVerified { get; set; }
}

public sealed class CreateIncidenceRequest : IncidenceRequest;
public sealed class UpdateIncidenceRequest : IncidenceRequest;

public sealed record CitizenSummaryDto(int Dni, string Name, string LastName);
public sealed record OperatorSummaryDto(int NLegajo, string Name, string LastName);

public sealed record IncidenceDto(
    int Id,
    DateTime Date,
    IncidenceType Type,
    string Description,
    IncidenceState State,
    int CitizenDni,
    int OperatorNLegajo,
    int AreaId,
    CitizenSummaryDto Citizen,
    OperatorSummaryDto Operator,
    AreaDto Area,
    string Address,
    string? NormalizedAddress,
    string Province,
    string Municipality,
    string Locality,
    double? Latitude,
    double? Longitude,
    bool LocationVerified,
    bool IsActive);

public sealed record NormalizedAddressDto(
    string Address,
    string NormalizedAddress,
    string Province,
    string Municipality,
    string Locality,
    double? Latitude,
    double? Longitude,
    bool LocationVerified);
