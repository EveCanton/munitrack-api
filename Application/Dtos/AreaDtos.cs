using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

public sealed class AreaRequest
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }
}

public sealed record AreaDto(int Id, string Name, string? Description, bool IsActive);
