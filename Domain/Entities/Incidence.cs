using Domain.Enum;

namespace Domain.Entities;

public class Incidence
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public IncidenceType Type { get; set; }
    public string Description { get; set; } = string.Empty;
    public IncidenceState State { get; set; } = IncidenceState.Started;
    public int CitizenDni { get; set; }
    public Citizen Citizen { get; set; } = null!;
    public int OperatorNLegajo { get; set; }
    public Operator Operator { get; set; } = null!;
    public int AreaId { get; set; }
    public Area Area { get; set; } = null!;
    public string Address { get; set; } = string.Empty;
    public string? NormalizedAddress { get; set; }
    public string Province { get; set; } = "Santa Fe";
    public string Municipality { get; set; } = "Granadero Baigorria";
    public string Locality { get; set; } = "Granadero Baigorria";
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public bool LocationVerified { get; set; }
    public bool IsDeleted { get; set; }
}
