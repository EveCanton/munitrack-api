using System.ComponentModel.DataAnnotations;
using Domain.Enum;

namespace Application.Dtos;

public sealed class OperatorLoginRequest
{
    [Range(1, int.MaxValue)]
    public int NLegajo { get; set; }

    [Required, MinLength(8)]
    public string Password { get; set; } = string.Empty;
}

public sealed class CitizenLoginRequest
{
    [Range(1, int.MaxValue)]
    public int Dni { get; set; }

    [Required, MinLength(8)]
    public string Password { get; set; } = string.Empty;
}

public sealed class ChangePasswordRequest
{
    [Required]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required, MinLength(8)]
    public string NewPassword { get; set; } = string.Empty;
}

public sealed record AuthUserDto(string Id, string DisplayName, Role Role);
public sealed record AuthResponse(string AccessToken, DateTime ExpiresAt, bool MustChangePassword, AuthUserDto User);
public sealed record AuthenticatedAccount(string Id, string Name, string LastName, Role Role, bool MustChangePassword);
