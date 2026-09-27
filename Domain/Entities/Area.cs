namespace Domain.Entities;

public class Area
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsDeleted { get; set; }
    public ICollection<Incidence> Incidences { get; set; } = new List<Incidence>();
}
