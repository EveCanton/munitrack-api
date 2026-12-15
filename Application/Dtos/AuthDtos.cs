using System.ComponentModel.DataAnnotations;
using Domain.Enum;

namespace Application.Dtos;

public class OperatorLoginRequest
{
    [Range(1, int.MaxValue)]
    public int NLegajo { get; set; }

    [Required, MinLength(8)]
    public string Password { get; set; } = string.Empty;
}

public class CitizenLoginRequest
{
    [Range(1, int.MaxValue)]
    public int Dni { get; set; }

    [Required, MinLength(8)]
    public string Password { get; set; } = string.Empty;
}

public class ChangePasswordRequest
{
    [Required]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required, MinLength(8)]
    public string NewPassword { get; set; } = string.Empty;
}

public class AuthUserDto
{
    public string Id { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public Role Role { get; set; }
}

public class AuthenticatedUserDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public Role Role { get; set; }
    public bool MustChangePassword { get; set; }
}

public class AuthResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public bool MustChangePassword { get; set; }
    public AuthUserDto User { get; set; } = new();
}
