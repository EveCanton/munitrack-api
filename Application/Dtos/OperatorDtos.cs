using System.ComponentModel.DataAnnotations;
using Domain.Enum;

namespace Application.Dtos;

public class CreateOperatorRequest
{
    [Range(1, int.MaxValue)]
    public int NLegajo { get; set; }

    [Range(1_000_000, 99_999_999)]
    public int Dni { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required, MinLength(8), StringLength(100)]
    public string Password { get; set; } = string.Empty;

    [Required, StringLength(30, MinimumLength = 6)]
    public string Phone { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public Role Role { get; set; }
}

public class UpdateOperatorRequest
{
    [Range(1_000_000, 99_999_999)]
    public int Dni { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [MinLength(8), StringLength(100)]
    public string? Password { get; set; }

    [Required, StringLength(30, MinimumLength = 6)]
    public string Phone { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public Role Role { get; set; }
}

public class OperatorDto
{
    public int NLegajo { get; set; }
    public int Dni { get; set; }
    public string Name { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public Role Role { get; set; }
    public bool IsActive { get; set; }
}
