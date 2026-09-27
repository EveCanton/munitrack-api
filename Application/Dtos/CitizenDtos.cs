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

public sealed class UpdateCitizenRequest : CitizenRequest;

public sealed record CitizenDto(
    int Dni,
    string Name,
    string LastName,
    string Email,
    string Phone,
    string Address,
    bool MustChangePassword,
    bool IsActive);

public sealed record CreateCitizenResponse(CitizenDto Citizen, string TemporaryPassword);
public sealed record ResetPasswordResponse(string TemporaryPassword);
