using Domain.Enum;

namespace Domain.Entities;

public class Operator
{
    public int NLegajo { get; set; }
    public int DNI { get; set; }
    public string Name { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public Role Role { get; set; }
    public bool IsDeleted { get; set; }
    public ICollection<Incidence> Incidences { get; set; } = new List<Incidence>();
}
