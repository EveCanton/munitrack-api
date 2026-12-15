using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.Dtos;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace MuniTrack_API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IConfiguration _configuration;

    public AuthController(IAuthService authService, IConfiguration configuration)
    {
        _authService = authService;
        _configuration = configuration;
    }

    [HttpPost("operators/login")]
    public async Task<ActionResult<AuthResponse>> LoginOperator(OperatorLoginRequest request)
    {
        var user = await _authService.ValidateOperatorAsync(request);
        if (user is null)
        {
            return Problem(title: "El legajo o la contraseña son incorrectos.",
                statusCode: StatusCodes.Status401Unauthorized);
        }

        return Ok(CreateAuthResponse(user));
    }

    [HttpPost("citizens/login")]
    public async Task<ActionResult<AuthResponse>> LoginCitizen(CitizenLoginRequest request)
    {
        var user = await _authService.ValidateCitizenAsync(request);
        if (user is null)
        {
            return Problem(title: "El DNI o la contraseña son incorrectos.",
                statusCode: StatusCodes.Status401Unauthorized);
        }

        return Ok(CreateAuthResponse(user));
    }

    [Authorize(Policy = AuthorizationPolicies.CitizenAccess)]
    [HttpPost("citizens/change-password")]
    public async Task<IActionResult> ChangeCitizenPassword(
        ChangePasswordRequest request)
    {
        await _authService.ChangeCitizenPasswordAsync(GetSubject(), request);
        return NoContent();
    }

    private AuthResponse CreateAuthResponse(AuthenticatedUserDto user)
    {
        var authentication = _configuration.GetSection("Authentication");
        var issuer = authentication["Issuer"]
            ?? throw new InvalidOperationException("Authentication:Issuer es obligatorio.");
        var audience = authentication["Audience"]
            ?? throw new InvalidOperationException("Authentication:Audience es obligatorio.");
        var secretForKey = authentication["SecretForKey"]
            ?? throw new InvalidOperationException("Authentication:SecretForKey es obligatorio.");
        var expirationMinutes = authentication.GetValue<int?>("ExpirationMinutes") ?? 60;
        var now = DateTime.UtcNow;
        var expiresAt = now.AddMinutes(expirationMinutes);

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretForKey));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        var claimsForToken = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.GivenName, user.Name),
            new(JwtRegisteredClaimNames.FamilyName, user.LastName),
            new("role", user.Role.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer,
            audience,
            claimsForToken,
            notBefore: now,
            expires: expiresAt,
            signingCredentials: credentials);

        return new AuthResponse
        {
            AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAt = expiresAt,
            MustChangePassword = user.MustChangePassword,
            User = new AuthUserDto
            {
                Id = user.Id,
                DisplayName = $"{user.Name} {user.LastName}",
                Role = user.Role
            }
        };
    }

    private int GetSubject()
    {
        var subject = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        return int.TryParse(subject, out var id)
            ? id
            : throw new UnauthorizedAccessException("El token no contiene un identificador válido.");
    }
}
