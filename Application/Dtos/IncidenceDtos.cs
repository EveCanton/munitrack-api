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

public class CreateIncidenceRequest : IncidenceRequest
{
}

public class UpdateIncidenceRequest : IncidenceRequest
{
}

public class CitizenSummaryDto
{
    public int Dni { get; set; }
    public string Name { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}

public class OperatorSummaryDto
{
    public int NLegajo { get; set; }
    public string Name { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}

public class IncidenceDto
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public IncidenceType Type { get; set; }
    public string Description { get; set; } = string.Empty;
    public IncidenceState State { get; set; }
    public int CitizenDni { get; set; }
    public int OperatorNLegajo { get; set; }
    public int AreaId { get; set; }
    public CitizenSummaryDto Citizen { get; set; } = new();
    public OperatorSummaryDto Operator { get; set; } = new();
    public AreaDto Area { get; set; } = new();
    public string Address { get; set; } = string.Empty;
    public string? NormalizedAddress { get; set; }
    public string Province { get; set; } = string.Empty;
    public string Municipality { get; set; } = string.Empty;
    public string Locality { get; set; } = string.Empty;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public bool LocationVerified { get; set; }
    public bool IsActive { get; set; }
}

public class NormalizedAddressDto
{
    public string Address { get; set; } = string.Empty;
    public string NormalizedAddress { get; set; } = string.Empty;
    public string Province { get; set; } = string.Empty;
    public string Municipality { get; set; } = string.Empty;
    public string Locality { get; set; } = string.Empty;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public bool LocationVerified { get; set; }
}
