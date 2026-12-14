using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

public class CitizenRequest
{
    [Range(1_000_000, 99_999_999)]
    public int Dni { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(30, MinimumLength = 6)]
    public string Phone { get; set; } = string.Empty;

    [Required, StringLength(300)]
    public string Address { get; set; } = string.Empty;
}

public class UpdateCitizenRequest : CitizenRequest
{
}

public class CitizenDto
{
    public int Dni { get; set; }
    public string Name { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public bool MustChangePassword { get; set; }
    public bool IsActive { get; set; }
}

public class CreateCitizenResponse
{
    public CitizenDto Citizen { get; set; } = new();
    public string TemporaryPassword { get; set; } = string.Empty;
}

public class ResetPasswordResponse
{
    public string TemporaryPassword { get; set; } = string.Empty;
}
